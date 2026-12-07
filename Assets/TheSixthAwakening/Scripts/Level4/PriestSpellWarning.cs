using UnityEngine;  // gives access to Unity's classes
namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    public class PriestSpellWarning : MonoBehaviour  // draws the line that warns where the Priest's next spell goes
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        private LineRenderer line;  // the Line Renderer that draws the warning
        void Start()  // Start runs once when the scene begins
        {
            line = gameObject.AddComponent<LineRenderer>();  // add a Line Renderer
            line.sharedMaterial = level.warning.sharedMaterial;  // same material as the floor warning
            line.startWidth = line.endWidth = .035f;  // a thin line
            line.sortingOrder = 24;  // draw it above the level art
            line.useWorldSpace = true;  // line points are world positions
        }
        void LateUpdate()  // LateUpdate runs after the boss has moved
        {
            line.enabled = level.Phase == 3 && level.BossState == 1 && !level.Dead;  // show it only while the Priest is getting ready to cast in the boss phase
            if (!line.enabled) return;  // stop here if it is hidden
            Vector3 origin = level.bossBody.position + Vector2.up * 1.2f;  // the Priest's hands
            line.startColor = line.endColor = new Color(1, .7f, .15f, .7f);  // orange colour
            if (level.BossPattern == 2)  // if the next spell is the nova (a ring of bolts)
            {
                line.positionCount = 25;  // 25 points make a circle
                for (int i = 0; i < 25; i++)  // for each point
                {
                    float angle = i * Mathf.PI * 2 / 24;  // its angle around the circle
                    line.SetPosition(i, origin + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.2f);  // place it on a circle around the Priest
                }
            }
            else  // otherwise the spell is aimed
            {
                line.positionCount = 2;  // a straight line needs 2 points
                line.SetPosition(0, origin);  // start at the Priest
                line.SetPosition(1, level.warning.transform.position);  // end at the floor warning
            }
        }
    }
}
