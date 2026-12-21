using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using Avalonia;
using Avalonia.OpenGL;
using Silk.NET.OpenGLES;

namespace SteelsCAM.CadCam.Shared.Graphics.Scene3D
{
    internal sealed class GlSceneRenderer(GL gl) : IDisposable
    {
        private const int MaxLights = 16;
        private readonly Dictionary<object, Buffers> meshes = [];
        private readonly Dictionary<object, Buffers> segments = [];
        private readonly List<object> unusedMeshes = [];
        private readonly List<object> unusedSegments = [];
        private int frameNumber;
        private object? bufferScope;
        private uint program;
        private Uniforms uniforms;
        private uint framebuffer;
        private uint colorBuffer;
        private uint depthBuffer;
        private PixelSize size;
        private Matrix4x4? transform;
        private (SceneMaterial? Front, SceneMaterial? Back)? materials;
        private SceneLight[]? uploadedLights;
        private Vector3? uploadedAmbient;
        internal int SampleCount { get; private set; }

        private sealed class Buffers(uint vao, uint vertices, uint indices, int vectors)
        {
            internal readonly uint Vao = vao;
            internal readonly uint Vertices = vertices;
            internal readonly uint Indices = indices;
            internal readonly int Vectors = vectors;
            internal int Count;
            internal object? Source;
            internal int LastFrame;
            internal bool Retain;
        }

        private readonly struct Uniforms(GL gl, uint program)
        {
            internal readonly int WorldToClip = gl.GetUniformLocation(program, "worldToClip");
            internal readonly int Model = gl.GetUniformLocation(program, "model");
            internal readonly int NormalTransform = gl.GetUniformLocation(program, "normalTransform");
            internal readonly int Eye = gl.GetUniformLocation(program, "eye");
            internal readonly int Perspective = gl.GetUniformLocation(program, "perspective");
            internal readonly int PerspectiveDepthScale = gl.GetUniformLocation(program, "perspectiveDepthScale");
            internal readonly int LightCount = gl.GetUniformLocation(program, "lightCount");
            internal readonly int LightDirections = gl.GetUniformLocation(program, "lightDirections[0]");
            internal readonly int LightColors = gl.GetUniformLocation(program, "lightColors[0]");
            internal readonly int Ambient = gl.GetUniformLocation(program, "ambient");
            internal readonly int Viewport = gl.GetUniformLocation(program, "viewport");
            internal readonly int MaterialSides = gl.GetUniformLocation(program, "materialSides");
            internal readonly int PipeBrightness = gl.GetUniformLocation(program, "pipeBrightness");
            internal readonly int StrokeOffset = gl.GetUniformLocation(program, "strokeOffset");
            internal readonly int StrokeColor = gl.GetUniformLocation(program, "strokeColor");
            internal readonly int Thickness = gl.GetUniformLocation(program, "thickness");
            internal readonly int DepthOffset = gl.GetUniformLocation(program, "depthOffset");
            internal readonly int DashScale = gl.GetUniformLocation(program, "dashScale");

            internal readonly MaterialUniforms Front = new(gl.GetUniformLocation(program, "frontDiffuse"),
                gl.GetUniformLocation(program, "frontEmission"), gl.GetUniformLocation(program, "frontSpecular"));
            internal readonly MaterialUniforms Back = new(gl.GetUniformLocation(program, "backDiffuse"),
                gl.GetUniformLocation(program, "backEmission"), gl.GetUniformLocation(program, "backSpecular"));
        }

        private readonly record struct MaterialUniforms(int Diffuse, int Emission, int Specular);

        internal static GL Bind(GlInterface source)
        {
            ReadOnlySpan<string> entryPoints =
            [
                "glGetString", "glGetIntegerv", "glGetError", "glViewport", "glClearBufferfv",
                "glEnable", "glDisable", "glDepthFunc", "glDepthMask", "glColorMask", "glFrontFace",
                "glGenFramebuffers", "glDeleteFramebuffers", "glBindFramebuffer", "glCheckFramebufferStatus",
                "glBlitFramebuffer", "glGenRenderbuffers", "glDeleteRenderbuffers", "glBindRenderbuffer",
                "glRenderbufferStorage", "glFramebufferRenderbuffer", "glCreateShader", "glShaderSource",
                "glCompileShader", "glGetShaderiv", "glGetShaderInfoLog", "glDeleteShader", "glCreateProgram",
                "glAttachShader", "glLinkProgram", "glGetProgramiv", "glGetProgramInfoLog", "glUseProgram", "glDeleteProgram",
                "glGetUniformLocation", "glUniform1i", "glUniform1f", "glUniform2f", "glUniform3f", "glUniform3fv",
                "glUniform4f", "glUniformMatrix4fv", "glGenBuffers", "glDeleteBuffers", "glBindBuffer", "glBufferData",
                "glGenVertexArrays", "glDeleteVertexArrays", "glBindVertexArray", "glEnableVertexAttribArray",
                "glVertexAttribPointer", "glVertexAttribDivisor", "glDrawArrays", "glDrawElements", "glDrawArraysInstanced"
            ];
            foreach (string name in entryPoints)
            {
                if (source.GetProcAddress(name) == IntPtr.Zero)
                {
                    throw new InvalidOperationException($"Required OpenGL entry point {name} is unavailable.");
                }
            }
            return GL.GetApi(source.GetProcAddress);
        }

        internal void Initialize(bool embedded, GlInterface source)
        {
            ClearInheritedErrors();
            string version = embedded ? "#version 300 es\nprecision highp float;\nprecision highp int;\n" : "#version 330 core\n";
            uint vertex = 0;
            uint fragment = 0;
            try
            {
                vertex = Compile(ShaderType.VertexShader, "vert", version);
                fragment = Compile(ShaderType.FragmentShader, "frag", version);
                program = gl.CreateProgram();
                gl.AttachShader(program, vertex);
                gl.AttachShader(program, fragment);
                gl.LinkProgram(program);
                gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out int linked);
                if (linked == 0)
                {
                    throw new InvalidOperationException($"OpenGL scene program link failed: {gl.GetProgramInfoLog(program)}");
                }

                uniforms = new Uniforms(gl, program);

                framebuffer = gl.GenFramebuffer();
                colorBuffer = gl.GenRenderbuffer();
                depthBuffer = gl.GenRenderbuffer();
                if (source.GetProcAddress("glRenderbufferStorageMultisample") != IntPtr.Zero)
                {
                    SampleCount = Math.Min(4, gl.GetInteger(GLEnum.MaxSamples));
                }

                CheckError("creating the scene resources");
            }
            finally
            {
                if (fragment != 0)
                {
                    gl.DeleteShader(fragment);
                }

                if (vertex != 0)
                {
                    gl.DeleteShader(vertex);
                }
            }
        }

        private uint Compile(ShaderType type, string stage, string version)
        {
            using Stream stream = typeof(GlSceneRenderer).Assembly.GetManifestResourceStream($"Scene3D.Scene.{stage}.glsl")
                ?? throw new InvalidOperationException($"The scene {stage} shader resource is missing.");
            using StreamReader reader = new(stream);
            string source = version + reader.ReadToEnd();
            uint shader = gl.CreateShader(type);
            try
            {
                gl.ShaderSource(shader, source);
                gl.CompileShader(shader);
                gl.GetShader(shader, ShaderParameterName.CompileStatus, out int compiled);
                return compiled == 0
                    ? throw new InvalidOperationException($"OpenGL scene {stage} shader failed: {gl.GetShaderInfoLog(shader)}")
                    : shader;
            }
            catch
            {
                gl.DeleteShader(shader);
                throw;
            }
        }

        internal void Draw(uint target, PixelSize pixels, SceneFrame frame)
        {
            try
            {
                DrawFrame(target, pixels, frame);
            }
            catch (InvalidOperationException error) when (SampleCount > 0)
            {
                Trace.TraceWarning($"OpenGL scene MSAA disabled: {error.Message}");
                SampleCount = 0;
                size = default;
                DrawFrame(target, pixels, frame);
            }
            finally
            {
                gl.BindVertexArray(0);
                gl.BindFramebuffer(FramebufferTarget.Framebuffer, target);
            }
        }

        private unsafe void DrawFrame(uint target, PixelSize pixels, SceneFrame frame)
        {
            gl.BindFramebuffer(FramebufferTarget.Framebuffer, target);
            CheckFramebuffer("Avalonia");
            gl.BindFramebuffer(FramebufferTarget.Framebuffer, framebuffer);
            if (size != pixels)
            {
                Allocate(colorBuffer, InternalFormat.Rgba8, FramebufferAttachment.ColorAttachment0, pixels);
                Allocate(depthBuffer, InternalFormat.DepthComponent32f, FramebufferAttachment.DepthAttachment, pixels);
                CheckFramebuffer("scene");
                CheckError("allocating the scene framebuffer");
                size = pixels;
            }

            gl.Viewport(0, 0, (uint)size.Width, (uint)size.Height);
            gl.Disable(EnableCap.ScissorTest);
            gl.Disable(EnableCap.CullFace);
            gl.Disable(EnableCap.Blend);
            gl.Enable(EnableCap.DepthTest);
            gl.FrontFace(FrontFaceDirection.Ccw);
            gl.DepthFunc(DepthFunction.Greater);
            gl.DepthMask(true);
            gl.ColorMask(true, true, true, true);
            Vector4 clear = Vector4.Zero;
            gl.ClearBuffer(GLEnum.Color, 0, &clear.X);
            gl.ClearBuffer(GLEnum.Depth, 0, &clear.X);
            gl.UseProgram(program);
            Matrix(uniforms.WorldToClip, frame.Projection.WorldToClip);
            Vector(uniforms.Eye, frame.Projection.Eye);
            gl.Uniform1(uniforms.Perspective, frame.Projection.Perspective ? 1 : 0);
            gl.Uniform1(uniforms.PerspectiveDepthScale, frame.Projection.PerspectiveDepthScale);
            gl.Uniform2(uniforms.Viewport, size.Width, (float)size.Height);
            if (uploadedAmbient != frame.Ambient)
            {
                Vector(uniforms.Ambient, frame.Ambient);
                uploadedAmbient = frame.Ambient;
            }
            if (uploadedLights != frame.Lights)
            {
                UploadLights(frame.Lights);
            }

            frameNumber++;
            if (bufferScope != frame.BufferScope)
            {
                foreach (Buffers buffer in meshes.Values)
                {
                    buffer.Retain = false;
                }

                foreach (Buffers buffer in segments.Values)
                {
                    buffer.Retain = false;
                }

                bufferScope = frame.BufferScope;
            }
            gl.Uniform1(uniforms.Thickness, 0f);
            for (int i = 0; i <= frame.Meshes.Length; i++)
            {
                if (i == frame.StrokeInsertionIndex)
                {
                    foreach (SceneStroke stroke in frame.Strokes)
                    {
                        DrawStroke(stroke, frame.StrokeScale);
                    }

                    gl.Uniform1(uniforms.Thickness, 0f);
                    gl.DepthMask(true);
                    foreach (ref readonly SceneMeshInstance mesh in frame.CompletedMeshes.Span)
                    {
                        DrawMesh(mesh);
                    }

                    foreach (ref readonly SceneMeshInstance mesh in frame.ContourMeshes.Span)
                    {
                        DrawMesh(mesh);
                    }
                }
                if (i < frame.Meshes.Length)
                {
                    DrawMesh(frame.Meshes[i]);
                }
            }
            gl.DepthMask(true);
            RemoveUnused(meshes, unusedMeshes);
            RemoveUnused(segments, unusedSegments);

            gl.BindFramebuffer(FramebufferTarget.ReadFramebuffer, framebuffer);
            gl.BindFramebuffer(FramebufferTarget.DrawFramebuffer, target);
            gl.BlitFramebuffer(0, 0, size.Width, size.Height, 0, 0, size.Width, size.Height,
                ClearBufferMask.ColorBufferBit, BlitFramebufferFilter.Nearest);
            CheckError("rendering and resolving the scene");
        }

        private unsafe void UploadLights(SceneLight[] lights)
        {
            if (lights.Length > MaxLights)
            {
                throw new InvalidOperationException($"The scene supports at most {MaxLights} lights.");
            }

            Vector3* directions = stackalloc Vector3[MaxLights];
            Vector3* colors = stackalloc Vector3[MaxLights];
            for (int i = 0; i < lights.Length; i++)
            {
                directions[i] = lights[i].Direction;
                colors[i] = lights[i].Color;
            }
            gl.Uniform1(uniforms.LightCount, lights.Length);
            gl.Uniform3(uniforms.LightDirections, (uint)lights.Length, (float*)directions);
            gl.Uniform3(uniforms.LightColors, (uint)lights.Length, (float*)colors);
            uploadedLights = lights;
        }

        private void Allocate(uint buffer, InternalFormat format, FramebufferAttachment attachment, PixelSize pixels)
        {
            gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, buffer);
            if (SampleCount > 0)
            {
                gl.RenderbufferStorageMultisample(RenderbufferTarget.Renderbuffer, (uint)SampleCount, format,
                    (uint)pixels.Width, (uint)pixels.Height);
            }
            else
            {
                gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, format, (uint)pixels.Width, (uint)pixels.Height);
            }

            gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, attachment, RenderbufferTarget.Renderbuffer, buffer);
        }

        private void CheckFramebuffer(string owner)
        {
            GLEnum status = gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
            if (status != GLEnum.FramebufferComplete)
            {
                throw new InvalidOperationException($"The {owner} framebuffer is incomplete ({status}).");
            }
        }

        private void ClearInheritedErrors()
        {
            for (int i = 0; i < 16; i++)
            {
                GLEnum error = gl.GetError();
                if (error == GLEnum.NoError)
                {
                    return;
                }

                if (error == GLEnum.ContextLost)
                {
                    break;
                }

                Trace.TraceWarning($"Avalonia left OpenGL error {error} before scene initialization.");
            }
            throw new InvalidOperationException("The OpenGL context could not be used for scene initialization.");
        }

        private void CheckError(string operation)
        {
            GLEnum error = gl.GetError();
            if (error == GLEnum.NoError)
            {
                return;
            }
            // Discard pending errors so a single-sample retry can report its own status.
            for (int i = 0; i < 16 && gl.GetError() != GLEnum.NoError; i++)
            {
                if (error == GLEnum.ContextLost)
                {
                    break;
                }
            }
            throw new InvalidOperationException($"OpenGL error {error} while {operation}.");
        }

        private unsafe void DrawMesh(in SceneMeshInstance instance)
        {
            if (instance.Mesh.Triangles.Length == 0 || (instance.Front == null && instance.Back == null))
            {
                return;
            }

            object key = instance.DynamicBufferOwner ?? instance.Mesh;
            if (!meshes.TryGetValue(key, out Buffers? buffers) || !ReferenceEquals(buffers.Source, instance.Mesh))
            {
                buffers = UploadMesh(instance.Mesh, buffers, instance.DynamicBufferOwner != null);
                meshes[key] = buffers;
            }
            buffers.LastFrame = frameNumber;
            buffers.Retain = instance.RetainBuffer;
            if (transform != instance.Transform)
            {
                Matrix(uniforms.Model, instance.Transform);
                Matrix(uniforms.NormalTransform, Matrix4x4.Invert(instance.Transform, out Matrix4x4 inverse)
                    ? Matrix4x4.Transpose(inverse) : Matrix4x4.Identity);
                transform = instance.Transform;
            }
            if (materials != (instance.Front, instance.Back))
            {
                SceneMaterial front = instance.Front.GetValueOrDefault();
                gl.Uniform1(uniforms.PipeBrightness, front.PipeBrightness);
                gl.Uniform1(uniforms.MaterialSides, (instance.Front.HasValue ? 1 : 0) | (instance.Back.HasValue ? 2 : 0));
                Material(uniforms.Front, front);
                Material(uniforms.Back, instance.Back.GetValueOrDefault());
                materials = (instance.Front, instance.Back);
            }
            gl.BindVertexArray(buffers.Vao);
            if (buffers.Indices != 0)
            {
                gl.DrawElements(PrimitiveType.Triangles, (uint)buffers.Count, DrawElementsType.UnsignedInt, (void*)0);
            }
            else
            {
                gl.DrawArrays(PrimitiveType.Triangles, 0, (uint)buffers.Count);
            }
        }

        private unsafe Buffers UploadMesh(SceneMesh mesh, Buffers? previous, bool dynamic)
        {
            bool indexed = mesh.Normals.Length == mesh.Vertices.Length;
            bool quads = mesh.QuadFacingNormals != null;
            int count = indexed ? mesh.Vertices.Length : mesh.Triangles.Length;
            int vectors = quads ? 3 : 2;
            Vector3[] data = new Vector3[count * vectors];
            if (indexed)
            {
                for (int i = 0; i < count; i++)
                {
                    data[i * vectors] = mesh.Vertices[i];
                    data[(i * vectors) + 1] = mesh.Normals[i];
                    if (mesh.QuadFacingNormals is { } quadNormals)
                    {
                        data[(i * vectors) + 2] = quadNormals[i];
                    }
                }
            }
            else
            {
                for (int i = 0; i < count; i += 3)
                {
                    Vector3 a = mesh.Vertices[mesh.Triangles[i]];
                    Vector3 b = mesh.Vertices[mesh.Triangles[i + 1]];
                    Vector3 c = mesh.Vertices[mesh.Triangles[i + 2]];
                    Vector3 normal = Vector3.Cross(b - a, c - a);
                    data[2 * i] = a;
                    data[(2 * i) + 2] = b;
                    data[(2 * i) + 4] = c;
                    data[(2 * i) + 1] = data[(2 * i) + 3] = data[(2 * i) + 5] = normal;
                }
            }

            Buffers buffers = UploadVertices(previous, data, vectors, indexed, instanced: false, dynamic);
            buffers.Count = indexed ? mesh.Triangles.Length : count;
            buffers.Source = mesh;
            if (indexed)
            {
                gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, buffers.Indices);
                fixed (int* indices = mesh.Triangles)
                {
                    gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)mesh.Triangles.Length * sizeof(int),
                        indices, dynamic ? BufferUsageARB.DynamicDraw : BufferUsageARB.StaticDraw);
                }
            }
            return buffers;
        }

        private void DrawStroke(SceneStroke stroke, float scale)
        {
            if (stroke.Segments.Endpoints.Length < 2 || stroke.Thickness <= 0)
            {
                return;
            }

            object key = stroke.DynamicBufferOwner ?? stroke.Segments;
            if (!segments.TryGetValue(key, out Buffers? buffers) || !ReferenceEquals(buffers.Source, stroke.Segments))
            {
                buffers = UploadVertices(buffers, stroke.Segments.Endpoints, 2, indexed: false, instanced: true,
                    dynamic: stroke.DynamicBufferOwner != null);
                buffers.Count = stroke.Segments.Endpoints.Length / 2;
                buffers.Source = stroke.Segments;
                segments[key] = buffers;
            }
            buffers.LastFrame = frameNumber;
            buffers.Retain = stroke.RetainBuffer;
            Vector(uniforms.StrokeOffset, stroke.Offset);
            Vector(uniforms.StrokeColor, stroke.Color);
            gl.Uniform1(uniforms.Thickness, stroke.Thickness * scale);
            gl.Uniform1(uniforms.DepthOffset, stroke.DepthOffset);
            gl.Uniform1(uniforms.DashScale, stroke.DashScale);
            gl.DepthMask(stroke.WriteDepth);
            gl.DepthFunc(stroke.WriteDepth ? DepthFunction.Greater : DepthFunction.Gequal);
            gl.BindVertexArray(buffers.Vao);
            gl.DrawArraysInstanced(PrimitiveType.TriangleStrip, 0, 4, (uint)buffers.Count);
            gl.DepthFunc(DepthFunction.Greater);
        }

        private unsafe Buffers UploadVertices(Buffers? buffers, Vector3[] data, int vectors, bool indexed,
            bool instanced, bool dynamic)
        {
            if (buffers != null && (buffers.Vectors != vectors || buffers.Indices != 0 != indexed))
            {
                Delete(buffers);
                buffers = null;
            }
            bool configure = buffers == null;
            buffers ??= new Buffers(gl.GenVertexArray(), gl.GenBuffer(), indexed ? gl.GenBuffer() : 0, vectors);
            gl.BindVertexArray(buffers.Vao);
            gl.BindBuffer(BufferTargetARB.ArrayBuffer, buffers.Vertices);
            fixed (Vector3* positions = data)
            {
                gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)data.Length * (uint)sizeof(Vector3), positions,
                    dynamic ? BufferUsageARB.DynamicDraw : BufferUsageARB.StaticDraw);
            }

            if (configure)
            {
                for (uint i = 0; i < vectors; i++)
                {
                    gl.EnableVertexAttribArray(i);
                    gl.VertexAttribPointer(i, 3, VertexAttribPointerType.Float, false,
                        (uint)(vectors * sizeof(Vector3)), (void*)(i * sizeof(Vector3)));
                    if (instanced)
                    {
                        gl.VertexAttribDivisor(i, 1);
                    }
                }
            }
            return buffers;
        }

        private unsafe void Matrix(int location, Matrix4x4 matrix)
        {
            gl.UniformMatrix4(location, 1, false, &matrix.M11);
        }

        private void Vector(int location, Vector3 value)
        {
            gl.Uniform3(location, value.X, value.Y, value.Z);
        }

        private void Material(MaterialUniforms locations, SceneMaterial material)
        {
            Vector(locations.Diffuse, material.Diffuse);
            Vector(locations.Emission, material.Emission);
            gl.Uniform4(locations.Specular, material.Specular.X, material.Specular.Y, material.Specular.Z, material.Shininess);
        }

        private void RemoveUnused(Dictionary<object, Buffers> cache, List<object> unused)
        {
            foreach ((object key, Buffers buffers) in cache)
            {
                if (buffers.LastFrame != frameNumber && !buffers.Retain)
                {
                    unused.Add(key);
                }
            }
            foreach (object key in unused)
            {
                Delete(cache[key]);
                _ = cache.Remove(key);
            }
            unused.Clear();
        }

        private void Delete(Buffers buffers)
        {
            gl.DeleteVertexArray(buffers.Vao);
            gl.DeleteBuffer(buffers.Vertices);
            if (buffers.Indices != 0)
            {
                gl.DeleteBuffer(buffers.Indices);
            }
        }

        internal void ReleaseResources()
        {
            try
            {
                DeleteSceneResources();
            }
            finally
            {
                Dispose();
            }
        }

        private void DeleteSceneResources()
        {
            foreach (Buffers buffers in meshes.Values)
            {
                Delete(buffers);
            }

            foreach (Buffers buffers in segments.Values)
            {
                Delete(buffers);
            }

            if (framebuffer != 0)
            {
                gl.DeleteFramebuffer(framebuffer);
            }

            if (colorBuffer != 0)
            {
                gl.DeleteRenderbuffer(colorBuffer);
            }

            if (depthBuffer != 0)
            {
                gl.DeleteRenderbuffer(depthBuffer);
            }

            if (program != 0)
            {
                gl.DeleteProgram(program);
            }

        }

        public void Dispose()
        {
            gl.Dispose();
        }
    }
}
