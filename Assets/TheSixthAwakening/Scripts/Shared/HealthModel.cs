using System;  // gives access to basic C# types (Action, Math, Exception)

namespace SixthAwakening  // groups the shared scripts used by more than one level
{
    public enum HealthState  // the four health stages
    {
        Healthy,  // more than half health
        Wounded,  // half health or less
        Critical,  // a quarter health or less
        Dead  // no health left
    }

    // Engine-independent rules, shared by players, enemies and bosses.
    public sealed class HealthModel  // plain C# health rules (no Unity parts), easy to test
    {
        public int Maximum { get; private set; }  // the most health possible
        public int Current { get; private set; }  // the health right now

        public float Ratio  // health as a fraction from 0 to 1
        {
            get  // worked out every time it is read
            {
                return (float)Current / Maximum;  // current divided by maximum
            }
        }

        public bool IsDead  // true when no health is left
        {
            get  // worked out every time it is read
            {
                return Current == 0;  // zero health means dead
            }
        }

        public HealthState State  // which health stage applies now
        {
            get  // worked out every time it is read
            {
                if (IsDead)  // no health left
                {
                    return HealthState.Dead;  // dead
                }
                else  // otherwise
                {
                    if (Ratio <= .25f)  // a quarter or less
                    {
                        return HealthState.Critical;  // critical
                    }
                    else  // otherwise
                    {
                        if (Ratio <= .5f)  // half or less
                        {
                            return HealthState.Wounded;  // wounded
                        }
                        else  // otherwise
                        {
                            return HealthState.Healthy;  // healthy
                        }
                    }
                }
            }
        }

        public HealthModel(int maximum)  // makes a new health model with the given maximum
        {
            Reset(maximum);  // start full
        }

        public void Reset(int maximum)  // sets a new maximum and fills the health
        {
            if (maximum < 1)  // a maximum below 1 makes no sense
            {
                throw new ArgumentOutOfRangeException("maximum");  // stop with an error
            }

            Maximum = maximum;  // new maximum
            Current = maximum;  // full health
        }

        public int Damage(int amount)  // takes away health; gives back how much was really taken
        {
            if (amount <= 0 || IsDead)  // nothing to take, or already dead
            {
                return 0;  // nothing taken
            }

            int applied = Math.Min(Current, amount);  // never take more than what is left
            Current -= applied;  // lower the health
            return applied;  // tell the caller how much was taken
        }

        public int Heal(int amount)  // adds health; gives back how much was really added
        {
            if (amount <= 0 || IsDead)  // nothing to add, or dead (healing does not revive)
            {
                return 0;  // nothing added
            }

            int applied = (int)Math.Min((long)Maximum - Current, (long)amount);  // never go above the maximum
            Current += applied;  // raise the health
            return applied;  // tell the caller how much was added
        }
    }
}
