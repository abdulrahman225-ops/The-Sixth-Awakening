using System;  // gives access to basic C# types (Action, Math, Exception)
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.Events;  // lets the script use UnityEvents

namespace SixthAwakening  // groups the shared scripts
{
    [DisallowMultipleComponent]  // only one health component per object
    public sealed class HealthComponent : MonoBehaviour  // Unity component that wraps HealthModel and tells others when health changes
    {
        [SerializeField, Min(1)]  // shown in the Inspector, at least 1
        private int maximumHealth = 100;  // health the object starts with
        [SerializeField, Min(0)]  // shown in the Inspector, at least 0
        private float invulnerabilitySeconds = .35f;  // seconds of immunity after a hit
        [SerializeField]  // shown in the Inspector
        private UnityEvent onDamaged = new UnityEvent();  // run when the object is hurt
        [SerializeField]  // shown in the Inspector
        private UnityEvent onHealed = new UnityEvent();  // run when the object is healed
        [SerializeField]  // shown in the Inspector
        private UnityEvent onDied = new UnityEvent();  // run when the object dies
        public event Action<HealthComponent> Changed;  // scripts can listen to this to hear about any change
        private HealthModel model;  // the health rules
        private float vulnerableAt;  // the object cannot be hurt before this time
        private void Ensure()  // makes the model if it does not exist yet
        {
            if (model == null)  // if there is no model yet
            {
                model = new HealthModel(Mathf.Max(1, maximumHealth));  // make one with the Inspector maximum
            }
        }

        public int Current  // health right now
        {
            get  // worked out every time it is read
            {
                Ensure();  // make sure the model exists
                return model.Current;  // read it from the model
            }
        }

        public int Maximum  // the most health possible
        {
            get  // worked out every time it is read
            {
                Ensure();  // make sure the model exists
                return model.Maximum;  // read it from the model
            }
        }

        public float Ratio  // health as a fraction from 0 to 1
        {
            get  // worked out every time it is read
            {
                Ensure();  // make sure the model exists
                return model.Ratio;  // read it from the model
            }
        }

        public HealthState State  // the current health stage
        {
            get  // worked out every time it is read
            {
                Ensure();  // make sure the model exists
                return model.State;  // read it from the model
            }
        }

        public bool IsDead  // true when no health is left
        {
            get  // worked out every time it is read
            {
                Ensure();  // make sure the model exists
                return model.IsDead;  // read it from the model
            }
        }

        private void Awake()  // Awake runs before Start
        {
            Ensure();  // make the model
        }

        private void OnValidate()  // runs in the editor when a value is changed in the Inspector
        {
            maximumHealth = Mathf.Max(1, maximumHealth);  // keep the maximum at least 1
            invulnerabilitySeconds = Mathf.Max(0, invulnerabilitySeconds);  // keep the immunity at least 0
        }

        // Call once per confirmed hit, not every rendered frame. Block/parry logic runs before this.
        public bool ApplyDamage(int amount)  // hurts the object; true if it worked
        {
            Ensure();  // make sure the model exists
            if (amount <= 0 || model.IsDead || Time.time < vulnerableAt)  // nothing to do, already dead, or still immune
            {
                return false;  // no damage
            }

            bool wasAlive = !model.IsDead;  // was it alive before this hit?
            if (model.Damage(amount) == 0)  // take the damage; if nothing was taken
            {
                return false;  // no damage
            }

            vulnerableAt = Time.time + invulnerabilitySeconds;  // immune for a short while
            bool died = wasAlive && model.IsDead;  // did this hit kill it?
            if (Changed != null)  // if any script is listening
            {
                Changed(this);  // tell it health changed
            }

            onDamaged.Invoke();  // run the hurt event
            if (died)  // if it died
            {
                onDied.Invoke();  // run the death event
            }

            return true;  // damage done
        }

        public bool Heal(int amount)  // heals the object; true if it worked
        {
            Ensure();  // make sure the model exists
            if (model.Heal(amount) == 0)  // heal; if nothing was added
            {
                return false;  // no healing
            }

            if (Changed != null)  // if any script is listening
            {
                Changed(this);  // tell it health changed
            }

            onHealed.Invoke();  // run the healed event
            return true;  // healing done
        }

        // Explicit checkpoint/new-life action. Healing never revives a dead actor.
        public void ResetHealth()  // fills the health again (checkpoints and new lives)
        {
            Ensure();  // make sure the model exists
            model.Reset(Mathf.Max(1, maximumHealth));  // back to full health
            vulnerableAt = 0;  // no immunity
            if (Changed != null)  // if any script is listening
            {
                Changed(this);  // tell it health changed
            }
        }
    }
}
