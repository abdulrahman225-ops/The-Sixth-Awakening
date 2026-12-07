using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // One entry in the inventory catalogue. Items are descriptive: they carry no invented stats.
    public sealed class InventoryItem  // the data for one inventory item
    {
        public string id;  // short name used by the code and the pickups
        public string name;  // name shown in the inventory
        public string description;  // text shown when it is selected
        public string icon;  // which icon picture to draw
        public int tab; // Inventory.Equipment / KeyItems / Memories
        public int owner; // 0 = both characters, 1 = Kael only, 2 = Mira only
        public bool always; // equipment the character always carries
        public int value; // memory score awarded by the matching pickup (memories only)
        public Color tint = Color.white;  // colour of its icon
    }

    // Catalogue and ownership. Ownership lives in RunState.items so it survives retries and
    // scene reloads for the current session, and is cleared by RunState.NewRun().
    public static class Inventory  // the item list and what the player owns (static: one shared copy for the whole game)
    {
        public const int Equipment = 0;  // number of the Equipment tab
        public const int KeyItems = 1;  // number of the Key Items tab
        public const int Memories = 2;  // number of the Memories tab
        public const int Slots = 12;  // item slots shown on each tab
        public static readonly string[] TabNames =  // the tab titles
        {
            "EQUIPMENT",  // tab 0
            "KEY ITEMS",  // tab 1
            "MEMORIES"  // tab 2
        };
        public static string LastAdded { get; private set; }  // name of the last item picked up (for the "item added" note)
        public static float LastAddedAt { get; private set; } = -99;  // when it was picked up

        private static readonly List<InventoryItem> all = new List<InventoryItem>  // every item in the game
        {
            // Kael's equipment
            new InventoryItem  // a new entry in the catalogue
            {
                id = "guardian-sword",  // short name used by the code and the pickups
                name = "Guardian Sword",  // name shown in the inventory
                icon = "sword",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 1,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                description = "Kael's blade. J strikes after a short windup; each swing can hit a target once."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "guardian-armor",  // short name used by the code and the pickups
                name = "Guardian Armor",  // name shown in the inventory
                icon = "armor",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 1,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                description = "Weathered plate from his years as a guardian. K raises a brief parry against red attacks."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "ragged-cloak",  // short name used by the code and the pickups
                name = "Ragged Cloak",  // name shown in the inventory
                icon = "cloak",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 1,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                description = "Torn by the dream. Left Shift dodges through danger at the cost of stamina."  // text shown when it is selected
            },
            // Mira's equipment
            new InventoryItem  // a new entry in the catalogue
            {
                id = "mira-blade",  // short name used by the code and the pickups
                name = "Mira's Blade",  // name shown in the inventory
                icon = "dagger",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 2,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                description = "A slim, fast blade. J strikes; it breaks dream residue, conduits and chains."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "seal-bolt",  // short name used by the code and the pickups
                name = "Seal Bolt",  // name shown in the inventory
                icon = "amulet",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 2,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                description = "Mira's ranged bolt. L fires it in the direction she faces and costs stamina."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "crimson-scarf",  // short name used by the code and the pickups
                name = "Crimson Scarf",  // name shown in the inventory
                icon = "cloak",  // which icon picture to draw
                tab = Equipment,  // which tab lists it
                owner = 2,  // who carries it (1 = Kael, 2 = Mira)
                always = true,  // always carried, no pickup needed
                tint = new Color(1, .78f, .78f),  // colour of its icon
                description = "The scarf Kael remembers. Left Shift dodges; K parries what she faces."  // text shown when it is selected
            },
            // Key items, earned by progress
            new InventoryItem  // a new entry in the catalogue
            {
                id = "awakening-mark",  // short name used by the code and the pickups
                name = "Awakening Mark",  // name shown in the inventory
                icon = "key",  // which icon picture to draw
                tab = KeyItems,  // which tab lists it
                tint = new Color(.8f, 1, 1),  // colour of its icon
                description = "The sign of a saved awakening. When the dream drops you, you return to the last mark you touched."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "crimson-thread",  // short name used by the code and the pickups
                name = "Crimson Thread",  // name shown in the inventory
                icon = "thread",  // which icon picture to draw
                tab = KeyItems,  // which tab lists it
                description = "A thread from Mira's scarf, found where the dream tore open. She is alive."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "blue-seal",  // short name used by the code and the pickups
                name = "Blue Seal",  // name shown in the inventory
                icon = "amulet",  // which icon picture to draw
                tab = KeyItems,  // which tab lists it
                tint = new Color(.72f, .85f, 1),  // colour of its icon
                description = "The first seal of the throne room, released. The dream residue behind it can now be broken."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "gold-seal",  // short name used by the code and the pickups
                name = "Gold Seal",  // name shown in the inventory
                icon = "amulet",  // which icon picture to draw
                tab = KeyItems,  // which tab lists it
                tint = new Color(1, .9f, .6f),  // colour of its icon
                description = "The second seal, released. The way to Kael and the engine is open."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "engine-shard",  // short name used by the code and the pickups
                name = "Engine Shard",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = KeyItems,  // which tab lists it
                tint = new Color(.85f, .7f, 1),  // colour of its icon
                description = "A splinter of the dream engine. With Veyr fallen, only the last chains hold Kael."  // text shown when it is selected
            },
            // Memories, one per memory pickup in the level (ids match LevelPickup.id)
            new InventoryItem  // a new entry in the catalogue
            {
                id = "bronze-memory",  // short name used by the code and the pickups
                name = "Faded Memory",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = Memories,  // which tab lists it
                value = 1,  // memory points it is worth
                tint = new Color(1, .85f, .7f),  // colour of its icon
                description = "A corridor of chains. You have walked it before, haven't you?"  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "silver-memory",  // short name used by the code and the pickups
                name = "Clear Memory",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = Memories,  // which tab lists it
                value = 5,  // memory points it is worth
                description = "Mira's voice, mid-sentence. The words do not match the ones you remember."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "gold-memory",  // short name used by the code and the pickups
                name = "Bright Memory",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = Memories,  // which tab lists it
                value = 10,  // memory points it is worth
                tint = new Color(1, .93f, .65f),  // colour of its icon
                description = "A throne room you have never left."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "mira-memory",  // short name used by the code and the pickups
                name = "Mira's Memory",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = Memories,  // which tab lists it
                value = 5,  // memory points it is worth
                tint = new Color(1, .8f, .8f),  // colour of its icon
                description = "She never stopped looking for you."  // text shown when it is selected
            },
            new InventoryItem  // a new entry in the catalogue
            {
                id = "rescue-memory",  // short name used by the code and the pickups
                name = "The Last Memory",  // name shown in the inventory
                icon = "crystal",  // which icon picture to draw
                tab = Memories,  // which tab lists it
                value = 10,  // memory points it is worth
                tint = new Color(.8f, 1, .9f),  // colour of its icon
                description = "A fragment of a memory. Some truths refuse to fade."  // text shown when it is selected
            },
        };
        public static InventoryItem Find(string id)  // finds an item by its id
        {
            foreach (var item in all)  // go through every item
            {
                if (item.id == id)  // if the id matches
                {
                    return item;  // give it back
                }
            }

            return null;  // not found
        }

        public static bool Has(string id)  // true if the player has the item
        {
            var item = Find(id);  // find it
            return item != null && (item.always || RunState.items.Contains(id));  // it exists and is always carried or was picked up
        }

        // Adds a catalogued item. Unknown ids (for example healing pickups) are ignored. Returns true when newly added.
        public static bool Add(string id)  // adds an item to the player's inventory
        {
            var item = Find(id);  // find it
            if (item == null || item.always || !RunState.items.Add(id))  // unknown, always carried, or already owned
            {
                return false;  // nothing added
            }

            LastAdded = item.name;  // remember its name for the note
            LastAddedAt = Time.unscaledTime;  // remember when
            return true;  // added
        }

        // Items shown on a tab for the active character, in catalogue order.
        public static List<InventoryItem> For(int tab, bool mira)  // lists the items to show on a tab for Kael or Mira
        {
            var list = new List<InventoryItem>();  // a new empty list
            foreach (var item in all)  // go through every item
            {
                if (item.tab != tab)  // on another tab
                {
                    continue;  // skip it
                }

                if (item.owner == 1 && mira || item.owner == 2 && !mira)  // belongs to the other character
                {
                    continue;  // skip it
                }

                if (item.always || RunState.items.Contains(item.id))  // always carried or picked up
                {
                    list.Add(item);  // add it to the list
                }
            }

            return list;  // give the list back
        }

        public static int Total(int tab, bool mira)  // counts how many items a tab can hold for Kael or Mira
        {
            int count = 0;  // start at zero
            foreach (var item in all)  // go through every item
            {
                if (item.tab == tab && !(item.owner == 1 && mira || item.owner == 2 && !mira))  // on this tab and usable by this character
                {
                    count++;  // count it
                }
            }

            return count;  // give the count back
        }
    }
}
