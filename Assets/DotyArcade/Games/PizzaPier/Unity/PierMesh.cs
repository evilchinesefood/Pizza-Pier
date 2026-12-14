using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DotyArcade.Games.PizzaPier
{
    // A whole static prop shares one vertex-colour mesh and draws in one pass. Local +Y is up,
    // -Z is the side facing the player. Repeated parts reuse the same finished mesh.
    internal sealed class PierMesh
    {
        readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
        readonly List<Color32> c = new List<Color32>();
        readonly List<int> t = new List<int>();
        static readonly Vector3 Up = Vector3.up;
        const float Tau = Mathf.PI * 2;
        Vector3 origin;
        Quaternion rotation = Quaternion.identity;
        float unit = 1;
        public static Color32 Hue(int color, int opacity = 255) =>
            new Color32((byte)(color >> 16), (byte)(color >> 8), (byte)color, (byte)opacity);
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        public static Quaternion Q(float x = 0, float y = 0, float z = 0) => Quaternion.Euler(x, y, z);
        public static Vector3 Polar(float radians, float radius = 1) => V(Mathf.Sin(radians) * radius, 0, -Mathf.Cos(radians) * radius);

        public void Group(Vector3 position, Quaternion turn, float scale, Action<PierMesh> draw)
        {
            var p = origin; var q = rotation; float size = unit;
            origin += rotation * (position * unit);
            rotation *= turn; unit *= scale;
            draw(this);
            origin = p; rotation = q; unit = size;
        }
        int Add(Vector3 pt, Vector3 normal, Color32 color)
        {
            int index = v.Count;
            v.Add(origin + rotation * (pt * unit)); n.Add(rotation * normal); c.Add(color);
            return index;
        }
        void Face(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }
        void Quad(int a, int b, int d, int e) { Face(a, b, d); Face(a, d, e); }
        void Link(int start, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int a = start + i, b = start + (i + 1) % count;
                Quad(a, a + count, b + count, b);
            }
        }
        public Mesh Finish(string name)
        {
            var mesh = new Mesh { name = "Pizza Pier · " + name, indexFormat = v.Count > 65534 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetColors(c); mesh.SetTriangles(t, 0, true);
            mesh.UploadMeshData(true);
            return mesh;
        }
        public void Ball(int color, float x, float y, float z, float rx, float ry, float rz, int slices = 12, Quaternion tilt = default)
        {
            var p = V(x, y, z); var paint = Hue(color);
            Quaternion q = tilt.Equals(default(Quaternion)) ? Quaternion.identity : tilt;
            int steps = Mathf.Max(4, slices / 2);
            for (int j = 0; j <= steps; j++)
            {
                float angle = (j / (float)steps - .5f) * Mathf.PI;
                float h = Mathf.Sin(angle), r = Mathf.Cos(angle);
                int start = v.Count;
                for (int i = 0; i < slices; i++)
                {
                    var d = Polar(i * Tau / slices, r);
                    Add(p + q * V(d.x * rx, h * ry, d.z * rz),
                        q * V(d.x / rx, h / ry, d.z / rz).normalized, paint);
                }
                if (j != 0) Link(start - slices, slices);
            }
        }
        public void Bead(int color, Vector3 p, float r, int sides = 8) => Ball(color, p.x, p.y, p.z, r, r, r, sides);
        public void Can(int color, float x, float y, float z, float bottom, float height, float top = -1, int sides = 16,
                        Quaternion tilt = default)
        {
            if (top < 0) top = bottom;
            var p = V(x, y, z);
            var paint = Hue(color);
            Quaternion q = tilt.Equals(default(Quaternion)) ? Quaternion.identity : tilt;
            int start = v.Count;
            for (int j = 0; j < 4; j++)
            {
                bool upper = j > 1;
                float r = upper ? top : bottom, h = (upper ? .5f : -.5f) * height;
                int ring = v.Count;
                for (int i = 0; i < sides; i++)
                {
                    var d = Polar(i * Tau / sides);
                    var normal = j == 0 ? -Up : j == 3 ? Up : (d + Up * ((bottom - top) / height)).normalized;
                    Add(p + q * (d * r + Up * h), q * normal, paint);
                    if (i >= 2 && j == 0) Face(ring, ring + i - 1, ring + i);
                    if (i >= 2 && j == 3) Face(ring, ring + i, ring + i - 1);
                }
            }
            Link(start + sides, sides);
        }
        public void Rod(int color, Vector3 from, Vector3 to, float radius, int sides = 7, float end = -1)
        {
            var p = (from + to) * .5f;
            Can(color, p.x, p.y, p.z, radius, (to - from).magnitude, end, sides, Quaternion.FromToRotation(Up, to - from));
        }
        public void Ring(int color, float x, float y, float z, float radius, float tube, int sides = 20, Quaternion tilt = default)
        {
            var p = V(x, y, z); var paint = Hue(color);
            Quaternion q = tilt.Equals(default(Quaternion)) ? Quaternion.identity : tilt;
            for (int j = 0; j <= 6; j++)
            {
                float a = j * Tau / 6;
                int start = v.Count;
                for (int i = 0; i < sides; i++)
                {
                    var d = Polar(i * Tau / sides);
                    var normal = d * Mathf.Cos(a) + Up * Mathf.Sin(a);
                    Add(p + q * (d * radius + normal * tube), q * normal, paint);
                }
                if (j != 0) Link(start - sides, sides);
            }
        }
        public void Box(int color, float x, float y, float z, float w, float h, float d,
                        float bevel = .04f, Quaternion tilt = default, int curve = 2)
        {
            var paint = Hue(color); var p = V(x, y, z);
            Quaternion q = tilt.Equals(default(Quaternion)) ? Quaternion.identity : tilt;
            float b = Mathf.Min(bevel, Mathf.Min(w, Mathf.Min(h, d)) * .49f);
            float xr = w * .5f - b, yr = h * .5f - b, zr = d * .5f - b;
            int count = 4 * (curve + 1);
            for (int j = 0; j < 4; j++)
            {
                int start = v.Count;
                float sy = j >= 2 ? 1 : -1;
                for (int k = 0; k < 4; k++)
                {
                    var corner = V(k < 2 ? xr : -xr, sy * yr, k == 0 || k == 3 ? -zr : zr);
                    for (int i = 0; i <= curve; i++)
                    {
                        var dir = Polar((k + i / (float)curve) * Mathf.PI * .5f);
                        bool cap = j == 0 || j == 3;
                        var norm = cap ? Up * sy : dir;
                        var pos = corner + (cap ? (norm + dir * .36f) : dir) * b;
                        int idx = Add(p + q * pos, q * norm, paint);
                        if (idx > start + 1 && j == 0) Face(start, idx - 1, idx);
                        if (idx > start + 1 && j == 3) Face(start, idx, idx - 1);
                    }
                }
                if (j > 0) Link(start - count, count);
            }
        }
        public void Triangle(int color, Vector3 a, Vector3 b, Vector3 d)
        {
            var paint = Hue(color);
            var normal = Vector3.Cross(b - a, d - a).normalized;
            Face(Add(a, normal, paint), Add(b, normal, paint), Add(d, normal, paint));
            Face(Add(a, -normal, paint), Add(d, -normal, paint), Add(b, -normal, paint));
        }
        // Transparent contact patches use a soft second ring and one shared unlit material.
        public void Shade(float x, float y, float z, float rx, float rz, int alpha = 95, int tint = 0x531c28)
        {
            const int sides = 18;
            int center = Add(V(x, y, z), Up, Hue(tint, alpha));
            for (int j = 0; j < 2; j++)
            {
                int start = v.Count;
                for (int i = 0; i < sides; i++)
                {
                    var r = Polar(i * Tau / sides, j == 0 ? .56f : 1);
                    Add(V(x + rx * r.x, y, z + rz * r.z), Up, Hue(tint, j == 0 ? alpha * 2 / 3 : 0));
                    if (j == 0) Face(center, start + (i + 1) % sides, start + i);
                }
                if (j == 1) Link(start - sides, sides);
            }
        }
    }
}
