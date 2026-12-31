"""Emit the compile-time, reflection-free drawing contract registry from its explicit schema."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCHEMA = ROOT / "scripts/drawing_contracts.json"
OUTPUT = ROOT / "CadCam/Shared/ImportExport/DrawingJson.Contracts.cs"


def generate():
    document = json.loads(SCHEMA.read_text())
    schema = document["contracts"]
    additional = document["types"]
    contracts = {t["name"]: t for t in schema if not t["isEnum"] and not t["isAbstract"]}
    all_contracts = {t["name"]: t for t in schema}
    # Some implementation-only base classes have no persisted fields of their own.
    # Keep these links explicit so their serialized grandparents are never dropped.
    hierarchy = document.get("unserializedBases", {})

    def parent_contract(t):
        name = t["baseType"]
        seen = set()
        while name in hierarchy:
            if name in seen:
                raise ValueError(f"Cyclic drawing hierarchy at {name}")
            seen.add(name)
            name = hierarchy[name]
        return all_contracts.get(name)

    declarations = []
    registrations = []
    member_cache = {}
    callback_cache = {}
    member_methods = {t["name"]: "Fields" + str(i) for i, t in enumerate(schema)}

    def lineage(t):
        parent = parent_contract(t)
        return (lineage(parent) if parent else []) + [t]

    def receiver(t):
        return f"ref Unsafe.Unbox<{t['code']}>(o)" if t["isValue"] else f"({t['code']})o"

    count = 0
    for t in schema:
        if t["isEnum"]:
            continue
        own_members = []
        for m in sorted(t["members"], key=lambda m: m["tag"]):
            count += 1
            ident = f"M{count}"
            get = f"{ident}({receiver(t)})"
            if m["kind"] == "Field":
                declarations += [
                    f'        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = {json.dumps(m["name"])})]',
                    f'        private static extern ref {m["type"]} {ident}({"ref " if t["isValue"] else ""}{t["code"]} value);',
                ]
                setter = f"{get} = ({m['type']})v!"
            else:
                declarations += [
                    f'        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_{m["name"]}")]',
                    f'        private static extern {m["type"]} {ident}({"ref " if t["isValue"] else ""}{t["code"]} value);',
                ]
                if m.get("canSet", True):
                    declarations += [
                        f'        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_{m["name"]}")]',
                        f'        private static extern void {ident}Set({"ref " if t["isValue"] else ""}{t["code"]} value, {m["type"]} item);',
                    ]
                    setter = f"{ident}Set({receiver(t)}, ({m['type']})v!)"
                else:
                    setter = f"ValidateReadOnly({get}, v)"
            key = t["name"].split(".")[-1] + ":" + str(m["tag"])
            own_members.append(f'new({m["tag"]}, {json.dumps(m["name"])}, {json.dumps(key)}, typeof({m["type"]}), o => {get}, (o, v) => {setter})')
        member_cache[t["name"]] = own_members
        parent = parent_contract(t)
        parent_members = [".." + member_methods[parent["name"]] + "()"] if parent else []
        declarations.append(f'        private static DrawingMember[] {member_methods[t["name"]]}() => [')
        declarations.append(",\n".join("            " + m for m in parent_members + own_members))
        declarations.append("        ];")
        own_callbacks = {}
        for c in t["callbacks"]:
            target = f"Unsafe.Unbox<{t['code']}>(o)" if t["isValue"] else f"(({t['code']})o)"
            own_callbacks.setdefault(c["kind"], []).append(f'{target}.{c["name"]}({", ".join("default" for _ in c["args"])});')
        callback_cache[t["name"]] = own_callbacks

    for t in contracts.values():
        if t["skip"]:
            factory = f"() => ({t['code']})RuntimeHelpers.GetUninitializedObject(typeof({t['code']}))"
        elif t["isValue"]:
            factory = f"() => default({t['code']})"
        elif t["ctor"]:
            count += 1
            ident = f"New{count}"
            declarations += [
                "        [UnsafeAccessor(UnsafeAccessorKind.Constructor)]",
                f"        private static extern {t['code']} {ident}();",
            ]
            factory = ident
        else:
            raise ValueError(t)
        chain = lineage(t)
        before = [c for ancestor in chain for c in callback_cache.get(ancestor["name"], {}).get("BeforeSerialize", [])]
        after = [c for ancestor in reversed(chain) for c in callback_cache.get(ancestor["name"], {}).get("AfterDeserialize", [])]
        initialize = [c for ancestor in chain for c in callback_cache.get(ancestor["name"], {}).get("BeforeDeserialize", [])]
        registration = f'            RegisterObject<{t["code"]}>({json.dumps(t["name"])}, {factory}, {member_methods[t["name"]]}()'
        registration += ", " + ("o => { " + " ".join(before) + " }" if before else "null")
        registration += ", " + ("o => { " + " ".join(after) + " }" if after else "null")
        registration += ", " + ("o => { " + " ".join(initialize) + " }" if initialize else "null") + ");"
        registrations.append(registration)

    # Include the single closed generic contract used by nesting.
    nested = "global::SteelsFab.CadCam.CAM.Nesting.NestedList<global::SteelsFab.CadCam.Shared.Core.IDrawObject>"
    item_list = "global::System.Collections.Generic.List<global::SteelsFab.CadCam.Shared.Core.IDrawObject>"
    registrations.append(f'''            RegisterObject<{nested}>("nested-contour", () => new(), [
                new(1, "List", "NestedList:1", typeof({item_list}), o => (({nested})o).List,
                    (o, v) => (({nested})o).List = ({item_list}?)v)]);''')
    mapped = "global::SteelsFab.CadCam.Shared.Commands.MappedData"
    close = "global::SteelsFab.CadCam.Shared.Core.CloseShapeTool"
    declarations += [
        '[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "markedCloseShape")]',
        f"private static extern ref {close}? Marked({mapped} value);",
        '[UnsafeAccessor(UnsafeAccessorKind.Field, Name = "crossMarkedCloseShape")]',
        f"private static extern ref global::System.Collections.Generic.List<{close}>? CrossMarked({mapped} value);",
    ]
    registrations.append(f'''            RegisterObject<{mapped}>("marked-contour-map", () => new(), [
                new(1, "ParentCloseShapeId", "MappedData:1", typeof(string), o => (({mapped})o).ParentCloseShapeId, (o, v) => (({mapped})o).ParentCloseShapeId = (string?)v),
                new(2, "markedCloseShape", "MappedData:2", typeof({close}), o => Marked(({mapped})o), (o, v) => Marked(({mapped})o) = ({close}?)v),
                new(3, "crossMarkedCloseShape", "MappedData:3", typeof(global::System.Collections.Generic.List<{close}>), o => CrossMarked(({mapped})o), (o, v) => CrossMarked(({mapped})o) = (global::System.Collections.Generic.List<{close}>?)v)]);''')

    # Only collection shapes occurring in persisted members are needed. Explicitly recurse into
    # the generic arguments, rather than admitting arbitrary runtime collection types.
    needed = {m["type"] for t in schema for m in t["members"]}
    needed |= {
        item_list, "global::System.Collections.Generic.List<global::SteelsFab.CadCam.CAM.Parts.CAMShapeTool>",
        "global::System.Collections.Generic.List<global::SteelsFab.CadCam.CAM.Sheets.SheetStockDetails>",
    }
    lookup = {a["code"]: a for a in additional}
    pending = list(needed)
    while pending:
        a = lookup.get(pending.pop())
        if a:
            for arg in a["arguments"]:
                if arg not in needed:
                    needed.add(arg)
                    pending.append(arg)
    for code in sorted(needed):
        t = lookup.get(code)
        if not t:
            continue
        if t["isEnum"]:
            registrations.append(f'            RegisterScalar<{code}>({json.dumps(t["name"])}, v => (({t["underlying"]})v).ToString(CultureInfo.InvariantCulture), s => ({code}){t["underlying"]}.Parse(s, CultureInfo.InvariantCulture));')
        elif t["isArray"]:
            arg = t["arguments"][0]
            registrations.append(f'            RegisterCollection<{code}, {arg}>({json.dumps(code)}, count => new {arg}[count], v => v, (v, items) => {{ for (int i = 0; i < items.Count; i++) v[i] = ({arg})items[i]!; }});')
        elif t["definition"] in {
            "System.Collections.Generic.List`1", "System.Collections.Generic.HashSet`1",
            "System.Collections.ObjectModel.Collection`1", "System.Collections.Generic.IEnumerable`1"
        }:
            arg = t["arguments"][0]
            actual = code if t["definition"] != "System.Collections.Generic.IEnumerable`1" else f"global::System.Collections.Generic.List<{arg}>"
            registrations.append(f'            RegisterCollection<{code}, {arg}>({json.dumps(code)}, _ => new {actual}(), v => v, (v, items) => {{ foreach (object? item in items) {"_ = " if "HashSet" in actual else ""}(({actual})v).Add(({arg})item!); }});')
        elif t["definition"] == "System.Collections.Generic.Dictionary`2":
            key, value = t["arguments"]
            registrations.append(f'            RegisterDictionary<{code}, {key}, {value}>({json.dumps(code)}, () => new(), v => v, (v, k, item) => v.Add(k, item));')
    return """// <auto-generated/>
// Explicit drawing schema. Generated by scripts/generate_drawing_contracts.py.
// Private state is accessed through compile-time UnsafeAccessor stubs, never reflection.
#nullable enable
using System;
using System.Globalization;
using System.Runtime.CompilerServices;
namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static partial class DrawingJson
    {
        static partial void RegisterContracts()
        {
""" + "\n".join(registrations) + """
        }
""" + "\n".join(declarations) + """
    }
}
"""


if __name__ == "__main__":
    OUTPUT.write_text(generate())
