// AURORA UI kit, drawn entirely in code: roadside Americana under the aurora.
// Midnight-glass panels with an aurora edge glow, neon-outline buttons, a green Texas highway
// sign, a gas-station price board, an amber dashboard clock, and a prairie skyline with a
// water tower and windmill for the title screen.
//
// The member names (PaperPanel, Notebook, Dhaka, Ticket, Crimson, Paper...) are kept from the
// original kit so every screen keeps compiling; only what they draw has changed.
using UnityEngine;

namespace PhewaValley
{
    public static class Retro
    {
        // ── Palette ── (old names kept: Crimson = sunset accent, Gold = aurora teal, Paper = cream text, Ink = deep navy)
        public static readonly Color Navy = new Color(.035f, .055f, .12f), Midnight = new Color(.06f, .09f, .18f), Glass = new Color(.07f, .1f, .2f, .9f);
        public static readonly Color Teal = new Color(.2f, .92f, .78f), Violet = new Color(.58f, .45f, 1f), Sunset = new Color(1f, .5f, .24f), Rust = new Color(.72f, .28f, .17f);
        public static readonly Color Cream = new Color(.97f, .94f, .87f), Mist = new Color(.74f, .79f, .9f), SignGreen = new Color(.0f, .42f, .24f), Amber = new Color(1f, .7f, .25f);
        public static readonly Color Crimson = Sunset, CrimsonDark = Navy, Paper = Cream, Ink = Navy, Gold = Teal, FlagBlue = Violet, Lcd = Amber;

        public static Font Serif, Mono, Deva, Display;
        public static Texture2D PaperTex, DhakaTex, NotebookTex, LcdTex, Solid, CrimsonTex, ShadowTex, MountainTex, KeyTex, AuroraTex, PanelTex;
        public static GUIStyle Title, Heading, Body, Small, Label, Eyebrow, Ticket, TicketGold, Key, LcdText, Stamp, Field, Deva20, Panel, Card, SignText;
        static bool ready;

        public static void Init()
        {
            if (ready) return; ready = true;
            Display = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Arial Narrow", "Arial" }, 18);
            Serif = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Helvetica Neue", "Arial", "Segoe UI Symbol", "Segoe UI Emoji" }, 18);
            Mono = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Consolas", "Courier New", "Segoe UI Symbol" }, 18);
            Deva = Font.CreateDynamicFontFromOSFont(new[] { "Nirmala UI", "Mangal", "Arial Unicode MS", "Segoe UI Symbol" }, 18);
            Solid = Tex(1, 1, (x, y) => Color.white);
            ShadowTex = Tex(1, 1, (x, y) => new Color(0, 0, 0, .45f));

            // Midnight glass: a soft vertical gradient with faint grain.
            PaperTex = Tex(64, 256, (x, y) => { var c = Color.Lerp(new Color(.05f, .075f, .15f), new Color(.09f, .13f, .25f), y / 255f) * (1 - Noise(x, y) * .04f); c.a = .94f; return c; });
            // Aurora band: teal → green → violet, with a gentle shimmer.
            DhakaTex = Tex(256, 8, (x, y) => { var c = Aurora(x / 255f); c.a = .95f - Mathf.Abs(y - 3.5f) * .08f; return c; }, TextureWrapMode.Repeat);
            NotebookTex = Tex(256, 256, (x, y) =>
            {
                var c = Color.Lerp(new Color(.045f, .07f, .14f), new Color(.08f, .11f, .21f), y / 255f);
                if (x % 32 == 0 || y % 32 == 0) c += new Color(.03f, .05f, .08f); // faint blueprint grid
                c.a = .95f; return c;
            });
            PanelTex = Rounded(64, 14, new Color(.06f, .09f, .18f, .93f), new Color(.3f, .85f, .8f, .55f), 2);
            LcdTex = Rounded(64, 8, new Color(.07f, .05f, .03f, .95f), new Color(.55f, .38f, .14f, .9f), 2);
            CrimsonTex = Rounded(48, 10, new Color(.07f, .11f, .21f, .95f), new Color(.2f, .92f, .78f, .8f), 2);
            var hover = Rounded(48, 10, new Color(.13f, .55f, .52f, .97f), new Color(.6f, 1f, .92f, 1f), 2);
            var pressed = Rounded(48, 10, Sunset, new Color(1f, .85f, .6f), 2);
            var primary = Rounded(48, 10, Color.Lerp(Sunset, new Color(1f, .62f, .3f), .3f), new Color(1f, .82f, .55f), 2);
            KeyTex = Rounded(32, 7, new Color(.1f, .13f, .24f), Teal, 2);
            MountainTex = Skyline(1024, 200);
            AuroraTex = AuroraCurtain(512, 256);

            Title = Make(Display, 46, Cream, FontStyle.Bold); Heading = Make(Display, 26, Cream, FontStyle.Bold); Body = Make(Serif, 18, new Color(.9f, .92f, .97f)); Body.richText = true;
            Small = Make(Serif, 15, Mist); Label = Make(Serif, 16, Color.white); Label.wordWrap = false;
            Eyebrow = Make(Display, 14, Teal, FontStyle.Bold); Eyebrow.wordWrap = false;
            Deva20 = Make(Display, 20, Teal, FontStyle.Bold);
            SignText = Make(Display, 24, Color.white, FontStyle.Bold); SignText.wordWrap = false;
            Panel = new GUIStyle { normal = { background = PanelTex }, border = new RectOffset(16, 16, 16, 16) };
            Card = new GUIStyle(Panel);
            Ticket = new GUIStyle(GUI.skin.button) { font = Serif, fontSize = 17, alignment = TextAnchor.MiddleLeft, wordWrap = true, richText = true, padding = new RectOffset(16, 16, 8, 8), border = new RectOffset(12, 12, 12, 12),
                normal = { background = CrimsonTex, textColor = Cream }, hover = { background = hover, textColor = Color.white }, active = { background = pressed, textColor = Navy }, focused = { background = CrimsonTex, textColor = Cream } };
            TicketGold = new GUIStyle(Ticket) { font = Display, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { background = primary, textColor = Navy }, hover = { background = hover, textColor = Color.white } };
            Key = new GUIStyle(GUI.skin.label) { font = Display, fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, border = new RectOffset(8, 8, 8, 8), normal = { background = KeyTex, textColor = Teal } };
            LcdText = new GUIStyle(GUI.skin.label) { font = Display, fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Amber } };
            Stamp = Make(Display, 34, Teal, FontStyle.Bold); Stamp.alignment = TextAnchor.MiddleRight;
            Field = new GUIStyle(GUI.skin.textField) { font = Serif, fontSize = 17, border = new RectOffset(10, 10, 10, 10), normal = { background = KeyTex, textColor = Cream }, focused = { background = KeyTex, textColor = Color.white }, padding = new RectOffset(12, 12, 7, 7) };
        }

        static GUIStyle Make(Font f, int size, Color c, FontStyle style = FontStyle.Normal) => new GUIStyle(GUI.skin.label) { font = f, fontSize = size, fontStyle = style, wordWrap = true, normal = { textColor = c } };

        /// <summary>The signature gradient: aurora teal through green to violet.</summary>
        public static Color Aurora(float t)
        {
            t = Mathf.Repeat(t, 1);
            return t < .5f ? Color.Lerp(Teal, new Color(.35f, 1f, .55f), t * 2) : Color.Lerp(new Color(.35f, 1f, .55f), Violet, (t - .5f) * 2);
        }

        static float Noise(int x, int y) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (h & 0xffff) / 65535f; } }

        static Texture2D Tex(int w, int h, System.Func<int, int, Color> f, TextureWrapMode wrap = TextureWrapMode.Clamp, FilterMode filter = FilterMode.Bilinear)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = wrap, filterMode = filter };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, f(x, y));
            t.Apply(); return t;
        }

        /// <summary>A rounded rectangle with a border, drawn as a 9-slice texture.</summary>
        static Texture2D Rounded(int size, float radius, Color fill, Color border, float borderWidth)
        {
            return Tex(size, size, (x, y) =>
            {
                float cx = Mathf.Clamp(x + .5f, radius, size - radius), cy = Mathf.Clamp(y + .5f, radius, size - radius);
                float d = radius - Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(cx, cy)); // >0 inside
                if (d < 0) return new Color(0, 0, 0, 0);
                var lit = new Color(Mathf.Min(1, fill.r * 1.2f), Mathf.Min(1, fill.g * 1.2f), Mathf.Min(1, fill.b * 1.2f), fill.a);
                var c = d < borderWidth ? border : Color.Lerp(fill, lit, y / (float)size); // top a touch lighter
                c.a *= Mathf.Clamp01(d + .5f); // anti-aliased corners
                return c;
            });
        }

        /// <summary>Prairie skyline silhouette: rolling hills, a water tower, a windmill, a grain elevator and fence posts.</summary>
        static Texture2D Skyline(int w, int h)
        {
            return Tex(w, h, (x, y) =>
            {
                float ground = 46 + 22 * Mathf.Sin(x * .006f) + 10 * Mathf.Sin(x * .021f + 1.3f);
                bool solid = y < ground;
                // Water tower on legs, with a round tank (around x = 700).
                float tx = x - 700; if (Mathf.Abs(tx) < 3 && y < 150 || Mathf.Abs(tx - 26) < 3 && y < 150 || Mathf.Abs(tx + 26) < 3 && y < 150) solid = true;
                if (new Vector2(tx / 46f, (y - 160) / 26f).sqrMagnitude < 1) solid = true; if (Mathf.Abs(tx) < 10 && y > 182 && y < 196) solid = true;
                // Windmill (around x = 240): lattice tower and blades.
                float wx = x - 240; if (Mathf.Abs(wx) < 2 + (130 - y) * .05f && y < 130) solid = true;
                var hub = new Vector2(wx, y - 134); float ang = Mathf.Atan2(hub.y, hub.x); if (hub.magnitude < 34 && Mathf.Abs(Mathf.Sin(ang * 6)) > .55f) solid = true;
                // Grain elevator (around x = 900).
                if (x > 880 && x < 930 && y < 150 || x > 925 && x < 960 && y < 115 || x > 898 && x < 912 && y < 168) solid = true;
                // Fence posts along the ground.
                if (x % 38 < 2 && y < ground + 16 && x < 600) solid = true; if (Mathf.Abs(y - (ground + 11)) < 1 && x < 600) solid = true;
                return solid ? new Color(.02f, .03f, .07f, 1) : new Color(0, 0, 0, 0);
            });
        }

        /// <summary>Soft hanging curtains of aurora light for skies.</summary>
        static Texture2D AuroraCurtain(int w, int h)
        {
            return Tex(w, h, (x, y) =>
            {
                // Whole-number frequencies of 2π·u make the texture wrap seamlessly when it drifts sideways.
                float u = x / (float)w * Mathf.PI * 2, v = y / (float)h;
                float band = .5f + .15f * Mathf.Sin(u * 2 + Mathf.Sin(u * 3) * .6f) + .06f * Mathf.Sin(u * 7);
                float curtain = Mathf.Exp(-Mathf.Pow((v - band) * 5.5f, 2)) * (.55f + .45f * Mathf.Sin(u * 11 + Mathf.Sin(u * 2) * 3)) + Mathf.Exp(-Mathf.Pow((v - band - .18f) * 9, 2)) * .35f;
                float edges = Mathf.SmoothStep(0, 1, v / .18f) * Mathf.SmoothStep(0, 1, (1 - v) / .18f); // fade out top and bottom
                var c = Color.Lerp(Teal, Violet, Mathf.Clamp01((v - band) * 3 + .4f)); c.a = Mathf.Clamp01(curtain) * .85f * edges; return c;
            }, TextureWrapMode.Repeat);
        }

        public static void Fill(Rect r, Color c) { var old = GUI.color; GUI.color = c; GUI.DrawTexture(r, Solid); GUI.color = old; }

        /// <summary>A horizontal aurora band (the old dhaka border).</summary>
        public static void Dhaka(Rect r) => GUI.DrawTextureWithTexCoords(r, DhakaTex, new Rect(Time.unscaledTime * .03f, 0, Mathf.Max(1, r.width / 512f), 1));

        /// <summary>Midnight-glass panel with rounded corners, a soft drop shadow and an aurora edge glow.</summary>
        public static void PaperPanel(Rect r, bool bands = true)
        {
            var old = GUI.color; GUI.color = new Color(0, 0, 0, .5f); GUI.Box(new Rect(r.x + 4, r.y + 7, r.width, r.height), GUIContent.none, Panel); GUI.color = old;
            GUI.Box(r, GUIContent.none, Panel);
            if (bands) Dhaka(new Rect(r.x + 14, r.y + 2, r.width - 28, 3));
        }

        /// <summary>Card for objectives and the journal: glass with a blueprint grid and an aurora top edge.</summary>
        public static void Notebook(Rect r)
        {
            PaperPanel(r, false);
            GUI.DrawTextureWithTexCoords(new Rect(r.x + 4, r.y + 4, r.width - 8, r.height - 8), NotebookTex, new Rect(0, 0, r.width / 256f, r.height / 256f));
            Dhaka(new Rect(r.x + 12, r.y + 3, r.width - 24, 4));
        }

        /// <summary>Amber dashboard clock.</summary>
        public static void LcdPanel(Rect r, string text) { GUI.Box(r, GUIContent.none, new GUIStyle { normal = { background = LcdTex }, border = new RectOffset(8, 8, 8, 8) }); GUI.Label(r, text, LcdText); }

        public static void KeyCap(Rect r, string key) => GUI.Label(r, key, Key);

        /// <summary>A green Texas highway sign: white border, white lettering, a small shield on the left.</summary>
        public static void RoadSign(Rect r, string title, string subtitle)
        {
            Fill(new Rect(r.x + 4, r.y + 6, r.width, r.height), new Color(0, 0, 0, .4f));
            Fill(r, Color.white); Fill(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 6), SignGreen);
            Fill(new Rect(r.x + 7, r.y + 7, r.width - 14, 2), new Color(1, 1, 1, .85f)); Fill(new Rect(r.x + 7, r.yMax - 9, r.width - 14, 2), new Color(1, 1, 1, .85f));
            GUI.Label(new Rect(r.x + 18, r.y + 12, r.width - 30, 36), title.ToUpperInvariant(), new GUIStyle(SignText) { fontSize = 28 });
            if (!string.IsNullOrEmpty(subtitle)) GUI.Label(new Rect(r.x + 18, r.y + 48, r.width - 30, 26), subtitle, new GUIStyle(SignText) { fontSize = 15, fontStyle = FontStyle.Normal, normal = { textColor = new Color(.88f, .96f, .9f) } });
        }

        /// <summary>A gas-station price board: big amber digits on black.</summary>
        public static void PriceBoard(Rect r, string label, string value)
        {
            Fill(new Rect(r.x + 4, r.y + 6, r.width, r.height), new Color(0, 0, 0, .4f));
            Fill(r, new Color(.86f, .86f, .84f)); Fill(new Rect(r.x + 4, r.y + 4, r.width - 8, r.height - 8), new Color(.04f, .04f, .05f));
            GUI.Label(new Rect(r.x + 14, r.y + 6, r.width - 28, 20), label.ToUpperInvariant(), new GUIStyle(Eyebrow) { fontSize = 12, normal = { textColor = new Color(.85f, .85f, .82f) } });
            GUI.Label(new Rect(r.x + 10, r.y + 18, r.width - 22, r.height - 22), value, new GUIStyle(LcdText) { fontSize = 38, alignment = TextAnchor.MiddleRight });
        }

        /// <summary>Plain digits (the old kit converted numbers to Devanagari).</summary>
        public static string Devanagari(int n) => n.ToString();

        /// <summary>Horizontal meter with an optional highlighted zone.</summary>
        public static void Meter(Rect r, float value, float zoneMin = -1, float zoneMax = -1, Color? fill = null)
        {
            Fill(r, new Color(.02f, .03f, .07f, .9f)); var inner = new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4); Fill(inner, new Color(.13f, .17f, .28f));
            if (zoneMin >= 0) Fill(new Rect(inner.x + inner.width * zoneMin, inner.y, inner.width * (zoneMax - zoneMin), inner.height), new Color(.25f, .75f, .45f, .8f));
            Fill(new Rect(inner.x, inner.y, inner.width * Mathf.Clamp01(value), inner.height), fill ?? Teal);
            Fill(new Rect(inner.x + inner.width * Mathf.Clamp01(value) - 2, inner.y - 3, 4, inner.height + 6), Cream);
        }
    }
}
