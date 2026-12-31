# Original settings compatibility fixtures

These files were emitted with the **original application code**, before changing
settings persistence, at commit
`dfefc97cb75e3e534d0c1db3fd2d64757cd2456b` and protobuf-net **2.4.9**.
The same emitter at `5011b48f238e530cc5b2475a2003ccd4cffecf19` produced
byte-identical fixtures.

Do not regenerate these fixtures with the new JSON writer.

| Files | Original producer and coverage |
| --- | --- |
| `configuration.overrides.json` | Original `ConfigurationOverrides.Save`; 230 numeric-tag override paths. The configuration and every nested setting class were filled through their original protobuf members with nondefault strings (including Turkish/Chinese/quotes), booleans, nullable booleans, integers, long, single, double, enums, nullable enum, nested objects and populated repeated fields. |
| `configuration.expected.json` | Original `ConfigurationOverrides.Load` result, expressed as numeric-tag JSON for all 126 root members and their descendants. This deliberately tests the original reader's behavior, not assumptions about the serializer. |
| `configuration.pb` | Original `Serializer.Serialize<Configuration>`, preceded by `PB`; includes reference-wrapped objects, reference-wrapped repeated object items and repeated scalar fields. |
| `configuration.pb.expected.json` | Original `Serializer.Deserialize<Configuration>` result, including constructor/omitted-field behavior, independently of the v1 override reader. |
| `cost.*` | Every consumable price set to `23.75`, currency set to the non-ASCII test string. Both original v1 and PB output. |
| `audio.*` | Original single-tag simulator preference contract with mute enabled. Both v1 and PB output. |
| `colors.*` | Original appearance-test contract: background `Snow`, drawing `#80123456`. Both v1 and PB output. |
| `simulation.*` | Original simulator-test contract: width `120`, inches, material `42`, bevel distance `.25`, mute enabled and unrelated output-prefix setting retained. Both v1 and PB output. |

The exported closed settings schema contains 38 types, including nullable and
collection types. The `SheetPosition` property intentionally coerces all input to
`Type1` in the original application; the expected fixtures preserve that behavior.
Database-controlled values were exercised with database overrides disabled.

Key original-file SHA-256 checksums:

```text
7d65bee467a7e7bf1828cb54bb38f1b3b63e021d67bb52ecf0a0da092e437dcb  configuration.overrides.json
3c977ef5e6d6dfa38c8bea2c331da502e651e1c594f2bf74b1b11bbb79033460  configuration.pb
5d69c7568856b4375cc4e872325a51b715cb1bc09d3aa2e37f0c7421e50c0c2e  configuration.expected.json
2bf0d442ef680763f3d9041bccd6c1a0408db9f69d9ab421b7c05b9dd1e44ce5  configuration.pb.expected.json
```
