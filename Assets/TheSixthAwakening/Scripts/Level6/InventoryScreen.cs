using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Inventory screen for Level 6. FinalLevel adds this component to itself and owns the open/closed
    // state (I toggles, Escape closes); this class draws the screen and handles navigation.
    // Layout follows documents/design-pack-2026-11-11/sketches/01-inventory.png: character on the left,
    // three tabs over a 4 x 3 grid in the middle, selected item details on the right.
    public sealed class InventoryScreen : MonoBehaviour  // draws the Level 6 inventory screen
    {
        public FinalLevel level;  // link to the Level 6 manager
        public int Tab { get; private set; } = Inventory.Memories;  // which tab is open (starts on Memories)
        public int Selected { get; private set; }  // which slot is selected

        private const float W = 1280;  // layout width
        private const float H = 720;  // layout height
        private static readonly Color Iron = new Color(.07f, .06f, .07f, .97f);  // dark iron colour
        private static readonly Color Gold = new Color(.74f, .6f, .32f);  // gold colour
        private static readonly Color Paper = new Color(.93f, .87f, .77f);  // paper colour
        private static readonly Color PaperDark = new Color(.86f, .79f, .68f);  // darker paper colour
        private static readonly Color Ink = new Color(.16f, .13f, .12f);  // ink colour for text
        private static readonly Color Teal = new Color(.16f, .27f, .27f);  // teal colour for tabs
        private static readonly Color Crimson = new Color(.5f, .1f, .13f);  // crimson colour for the open tab
        private readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();  // icon pictures already loaded, by name
        private GUIStyle title;  // text style for the title
        private GUIStyle heading;  // text style for headings
        private GUIStyle body;  // text style for descriptions
        private GUIStyle small;  // text style for small notes
        private GUIStyle tabStyle;  // text style for tab names
        private GUIStyle light;  // text style for light text on dark
        bool Mira  // true when Mira is the character being played
        {
            get  // worked out every time it is read
            {
                return level.Stage >= 4;  // Mira from stage 4
            }
        }

        public List<InventoryItem> Items  // items on the open tab
        {
            get  // worked out every time it is read
            {
                return Inventory.For(Tab, Mira);  // ask the inventory for the list
            }
        }

        public InventoryItem SelectedItem  // the selected item, or nothing for an empty slot
        {
            get  // worked out every time it is read
            {
                var items = Items;  // items on the open tab
                if (Selected < items.Count)  // if the selected slot has an item
                {
                    return items[Selected];  // give it back
                }
                else  // otherwise
                {
                    return null;  // nothing
                }
            }
        }

        public void SetTab(int tab)  // opens a tab
        {
            Tab = (tab + 3) % 3;  // wrap around the 3 tabs
            Selected = 0;  // select the first slot
        }

        public void Move(int dx, int dy)  // moves the selection around the 4 x 3 grid
        {
            int column = Mathf.Clamp(Selected % 4 + dx, 0, 3), row = Mathf.Clamp(Selected / 4 + dy, 0, 2);  // new column and row, kept inside the grid
            Selected = row * 4 + column;  // slot number from row and column
        }

        void Update()  // Update runs once every frame
        {
            if (!level || !level.InventoryOpen || level.testInput)  // no level, inventory closed, or a test is running
            {
                return;  // stop here
            }

            if (Input.GetKeyDown(KeyCode.Q))  // Q pressed
            {
                SetTab(Tab - 1);  // tab to the left
            }

            if (Input.GetKeyDown(KeyCode.E))  // E pressed
            {
                SetTab(Tab + 1);  // tab to the right
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))  // 1 pressed
            {
                SetTab(0);  // Equipment tab
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))  // 2 pressed
            {
                SetTab(1);  // Key Items tab
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))  // 3 pressed
            {
                SetTab(2);  // Memories tab
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))  // left pressed
            {
                Move(-1, 0);  // move left
            }

            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))  // right pressed
            {
                Move(1, 0);  // move right
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))  // up pressed
            {
                Move(0, -1);  // move up
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))  // down pressed
            {
                Move(0, 1);  // move down
            }
        }

        Texture2D Icon(string name)  // loads an icon picture once, then reuses it
        {
            Texture2D texture;  // the picture
            if (!icons.TryGetValue(name, out texture))  // if it was not loaded before
            {
                texture = Resources.Load<Texture2D>("Inventory/" + name);  // load it from Resources/Inventory
                icons[name] = texture;  // remember it
            }

            return texture;  // give it back
        }

        static void Fill(Rect r, Color c)  // draws a filled rectangle
        {
            var saved = GUI.color;  // remember the colour
            GUI.color = c;  // use the given colour
            GUI.DrawTexture(r, Texture2D.whiteTexture);  // draw the rectangle
            GUI.color = saved;  // put the colour back
        }

        static void Frame(Rect r, Color c, float t)  // draws a rectangle outline
        {
            Fill(new Rect(r.x, r.y, r.width, t), c);  // top edge
            Fill(new Rect(r.x, r.yMax - t, r.width, t), c);  // bottom edge
            Fill(new Rect(r.x, r.y, t, r.height), c);  // left edge
            Fill(new Rect(r.xMax - t, r.y, t, r.height), c);  // right edge
        }

        void Draw(Rect r, string icon, Color tint)  // draws an icon inside a rectangle
        {
            var texture = Icon(icon);  // load the icon
            if (!texture)  // if it is missing
            {
                return;  // stop here
            }

            var saved = GUI.color;  // remember the colour
            GUI.color = tint;  // tint it
            GUI.DrawTexture(r, texture, ScaleMode.ScaleToFit);  // draw it, keeping its shape
            GUI.color = saved;  // put the colour back
        }

        void Styles()  // makes the text styles once
        {
            if (title != null)  // already made
            {
                return;  // stop here
            }

            title = new GUIStyle(GUI.skin.label)  // title style
            {
                fontSize = 26,  // big
                fontStyle = FontStyle.Bold,  // bold
                alignment = TextAnchor.MiddleCenter  // centred
            };
            heading = new GUIStyle(GUI.skin.label)  // heading style
            {
                fontSize = 20,  // medium
                fontStyle = FontStyle.Bold,  // bold
                alignment = TextAnchor.MiddleCenter  // centred
            };
            body = new GUIStyle(GUI.skin.label)  // description style
            {
                fontSize = 17,  // normal size
                wordWrap = true,  // long lines wrap
                alignment = TextAnchor.UpperCenter  // top centred
            };
            small = new GUIStyle(GUI.skin.label)  // small note style
            {
                fontSize = 14,  // small
                alignment = TextAnchor.MiddleCenter  // centred
            };
            tabStyle = new GUIStyle(GUI.skin.label)  // tab name style
            {
                fontSize = 15,  // small
                fontStyle = FontStyle.Bold,  // bold
                alignment = TextAnchor.MiddleCenter  // centred
            };
            light = new GUIStyle(GUI.skin.label)  // light text style
            {
                fontSize = 15,  // small
                alignment = TextAnchor.MiddleCenter  // centred
            };
            title.normal.textColor = light.normal.textColor = Paper;  // light text on the dark parts
            heading.normal.textColor = body.normal.textColor = small.normal.textColor = Ink;  // ink text on the paper parts
            tabStyle.normal.textColor = Paper;  // light tab names
        }

        void OnGUI()  // OnGUI draws the inventory or its hints
        {
            if (!level || level.CutscenePlaying)  // no level, or a cutscene is playing
            {
                return;  // stop here
            }

            Styles();  // make the text styles
            float scale = Mathf.Min(Screen.width / W, Screen.height / H);  // scale the 1280 x 720 layout to the window
            var matrix = GUI.matrix;  // remember the drawing matrix
            if (level.InventoryOpen)  // when the inventory is open
            {
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, .72f));  // darken the whole screen
            }

            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - W * scale) / 2, (Screen.height - H * scale) / 2, 0), Quaternion.identity, new Vector3(scale, scale, 1));  // centre and scale everything drawn below
            if (level.InventoryOpen)  // if open
            {
                DrawScreen();  // draw the inventory
            }
            else  // otherwise
            {
                DrawHints();  // draw the small hints
            }

            GUI.matrix = matrix;  // put the drawing matrix back
        }

        // Closed state: a small key reminder and a short notice when something new is added.
        void DrawHints()  // draws the hint and the "item added" note
        {
            if (level.Paused || level.Dead || level.Won)  // not while paused, dead or after winning
            {
                return;  // stop here
            }

            GUI.Label(new Rect(14, H - 34, 150, 24), "I  ·  INVENTORY", light);  // key reminder in the corner
            float age = Time.unscaledTime - Inventory.LastAddedAt;  // seconds since the last item was added
            if (age < 0 || age > 3 || Inventory.LastAdded == null)  // no recent item
            {
                return;  // stop here
            }

            var saved = GUI.color;  // remember the colour
            GUI.color = new Color(1, 1, 1, Mathf.Clamp01(3 - age));  // fade out during the third second
            var box = new Rect(W / 2 - 190, H - 86, 380, 40);  // the note box
            Fill(box, Iron);  // dark fill
            Frame(box, Gold, 2);  // gold edge
            GUI.Label(box, Inventory.LastAdded + " added  ·  press I", light);  // the note text
            GUI.color = saved;  // put the colour back
        }

        void DrawScreen()  // draws the open inventory
        {
            var panel = new Rect(100, 56, 1080, 608);  // the main panel
            Fill(panel, Iron);  // dark fill
            Frame(panel, Gold, 3);  // gold edge
            Fill(new Rect(panel.x + 12, panel.y + 58, panel.width - 24, panel.height - 114), Paper);  // the paper area
            GUI.Label(new Rect(panel.x, panel.y + 8, panel.width, 44), "INVENTORY", title);  // the title
            // Left: the character currently being played.
            var left = new Rect(124, 126, 270, 470);  // the character panel
            Frame(left, PaperDark, 2);  // its edge
            GUI.Label(new Rect(left.x, left.y + 8, left.width, 28), Mira ? "MIRA" : "KAEL", heading);  // the character's name
            Draw(new Rect(left.x + 20, left.y + 44, left.width - 40, 356), Mira ? "mira" : "kael", Color.white);  // the character's picture
            GUI.Label(new Rect(left.x, left.y + 408, left.width, 22), "HP " + level.Health + " / " + level.MaximumHealth, small);  // the character's health
            GUI.Label(new Rect(left.x, left.y + 432, left.width, 22), "Memory score " + level.Score, small);  // the memory score
            // Middle: tabs and the 4 x 3 grid.
            var items = Items;  // items on the open tab
            for (int i = 0; i < 3; i++)  // the three tabs
            {
                var tab = new Rect(414 + i * 138, 126, 132, 36);  // this tab's button area
                Fill(tab, i == Tab ? Crimson : Teal);  // crimson when open, teal otherwise
                Frame(tab, Gold, i == Tab ? 2 : 1);  // gold edge, thicker when open
                GUI.Label(tab, Inventory.TabNames[i], tabStyle);  // the tab name
                if (GUI.Button(tab, GUIContent.none, GUIStyle.none))  // tab clicked
                {
                    SetTab(i);  // open it
                    items = Items;  // refresh the item list
                }
            }

            var grid = new Rect(414, 170, 408, 356);  // the item grid
            Frame(grid, PaperDark, 2);  // its edge
            for (int i = 0; i < Inventory.Slots; i++)  // every slot
            {
                var cell = new Rect(grid.x + 10 + i % 4 * 98, grid.y + 10 + i / 4 * 114, 92, 106);  // this slot's area
                if (i < items.Count)  // if there is an item for it
                {
                    Draw(cell, items[i].icon, items[i].tint);  // draw the item's icon
                }
                else  // otherwise
                {
                    Draw(cell, "empty", Color.white);  // draw an empty slot
                }

                if (i == Selected)  // if it is selected
                {
                    Frame(cell, Gold, 3);  // gold edge
                }

                if (GUI.Button(cell, GUIContent.none, GUIStyle.none))  // slot clicked
                {
                    Selected = i;  // select it
                }
            }

            GUI.Label(new Rect(grid.x, grid.yMax + 8, grid.width, 22), items.Count + " / " + Inventory.Total(Tab, Mira) + " found", small);  // how many of this tab's items are found
            // Right: the selected item.
            var detail = new Rect(842, 126, 314, 470);  // the detail panel
            Frame(detail, PaperDark, 2);  // its edge
            var item = SelectedItem;  // the selected item
            if (item == null)  // an empty slot
            {
                GUI.Label(new Rect(detail.x, detail.y + 12, detail.width, 30), "EMPTY SLOT", heading);  // empty slot title
                GUI.Label(new Rect(detail.x + 20, detail.y + 270, detail.width - 40, 120), Tab == Inventory.Memories ? "Memory fragments you collect in the level appear here." : Tab == Inventory.KeyItems ? "Key items are earned as the story moves forward." : "Nothing equipped in this slot.", body);  // a hint about what goes on this tab
            }
            else  // an item
            {
                GUI.Label(new Rect(detail.x, detail.y + 12, detail.width, 30), item.name.ToUpperInvariant(), heading);  // its name
                Draw(new Rect(detail.x + 67, detail.y + 52, 180, 206), item.icon, item.tint);  // its icon, large
                Fill(new Rect(detail.x + 30, detail.y + 268, detail.width - 60, 1), PaperDark);  // a dividing line
                GUI.Label(new Rect(detail.x + 20, detail.y + 280, detail.width - 40, 130), item.description, body);  // its description
                if (item.tab == Inventory.Memories)  // if it is a memory
                {
                    GUI.Label(new Rect(detail.x, detail.y + 430, detail.width, 24), "Memory score +" + item.value, small);  // its score value
                }
            }

            GUI.Label(new Rect(panel.x, panel.yMax - 48, panel.width, 36), "ARROWS  SELECT          Q / E  CHANGE TAB          I / ESC  CLOSE", light);  // the controls
        }
    }
}
