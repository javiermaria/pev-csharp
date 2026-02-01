using System;

namespace CSharpExercises
{
    [Flags]
    public enum CharacterEffects : byte
    {
        None = 0,
        Burning = 1 << 0,
        Frozen = 1 << 1,
        Poisoned = 1 << 2,
        Paralyzed = 1 << 3,
        Frightened = 1 << 4,
        Blinded = 1 << 5
    }
    
    // When calculating distance, represents what formula to use.
    // - Euclidean is the straight line distance between two points. Hint: you need a square root, see Math.Sqrt
    // - Manhattan calculates the distance as movements in a grid using only horizontal or vertical movements.
    public enum DistanceStrategy
    {
        Euclidean = 0,
        Manhattan
    }

    // Represents a pair of X,Y coordinates in a 2D world 
    public struct Position
    {
        public double X;
        public double Y;

        public Position(double x, double y)
        {
            X = x;
            Y = y;
        }
        
        public static double Distance(Position p1, Position p2, DistanceStrategy strategy)
        {
            switch (strategy)
            {
                case DistanceStrategy.Euclidean:
                    return Math.Sqrt(Math.Pow((p2.X - p1.X), 2) + Math.Pow((p2.Y - p1.Y), 2));
                case DistanceStrategy.Manhattan:
                    return Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);
                default:
                    throw new NotSupportedException(nameof(strategy));
            }
        }
    }

    public class Character
    {
        public string Name;

        public Position Position;

        // Enforce the following rules in every function that changes the value of Health
        // - Health must be a value between 0 and MaxHealth
        // - Health must never be a negative number
        public int Health { get; private set; }

        public int MaxHealth { get; private set; }

        // Contains all the effects currently affecting this character, using a bit mask.
        public CharacterEffects ActiveEffects { get; private set; }

        // The character cannot ever be affected by these effects. Enforce this immunity in all functions.
        public CharacterEffects Immunities { get; private set; }

        public Character(string name, Position position, int maxHealth = 100, CharacterEffects immunities = CharacterEffects.None)
        {
            Name = name;
            Position = position;
            MaxHealth = maxHealth > 0 ? maxHealth : 100;
            Immunities = immunities;
            
            Health = MaxHealth;
            ActiveEffects = CharacterEffects.None;
        }
        
        public Character(string name, int coordX, int coordY, int maxHealth = 100, CharacterEffects immunities = CharacterEffects.None) : this(name, new Position(coordX, coordY), maxHealth, immunities) { }
        
        
        // The exercises start here
        // Implement the following functions to match the description in their respective comments
        
        
        // Update the X coordinate of the position to move 'amount' units
        // Negative values are allowed
        public void MoveHorizontal(int amount)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Update the Y coordinate of the position to move 'amount' units
        // Negative values are allowed
        public void MoveVertical(int amount)
        {
            // TODO
            throw new NotImplementedException();
        }
        
        // Set the position to the specified coordinates
        public void Teleport(int x, int y)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Return true if the character health is more than zero
        public bool IsAlive()
        {
            // TODO
            throw new NotImplementedException();
        }

        // Return a value between 0 and 1 indicating the relative health of the character. For example:
        // - 0.0 means the character has no health
        // - 0.5 means the character is at half health 
        // - 1.0 means the character is at full health
        public double GetRelativeHealth()
        {
            // TODO
            throw new NotImplementedException();
        }

        // Reduce the health by 'amount'
        // Return true if the character received any damage, false otherwise
        // Negative damage is not allowed
        public bool Damage(int amount)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Increase the health by 'amount'
        // Return true if the character received any healing
        // Negative healing is not allowed
        // It is not possible to heal a dead character
        public bool Heal(int amount)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Return true if the character is currently affected by any of these 'effects'
        public bool HasAnyEffects(CharacterEffects effects)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Return true if the character is currently affected by all the 'effects'
        public bool HasAllEffects(CharacterEffects effects)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Add 'effects' to _activeEffects using bitwise operators (| & ^)
        // Return true only if at least one of the effects were not active before, and was added by this function 
        // Remember to apply immunities!
        public bool AddEffects(CharacterEffects effects)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Remove 'effects' from _activeEffects using bitwise operators (| & ^)
        // Return true only if at least one of the effects was active before, and it was removed by this function
        public bool RemoveEffects(CharacterEffects effects)
        {
            // TODO
            throw new NotImplementedException();
        }
    }

    public class GameplayUtilities
    {
        // Returns the character in the 'characters' array with the highest current health.
        // If two characters are tied to the highest health, return the character that appears first in the array
        public static Character GetCharacterWithTheMostHealth(Character[] characters)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Returns an array with all the character in the 'players' array with all the 'effects' active.
        // The characters are in the same order as they would be in the original array
        public static Character[] GetCharactersWithEffect(Character[] characters, CharacterEffects effects)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Returns an array with the names of all the character in the 'players' array with at least one of the immunities
        // If 'immunities' is None, returns characters that have no immunities 
        // The names are in the same order as they would be in the original array
        public static string[] GetNamesOfCharactersWithImmunity(Character[] characters, CharacterEffects immunities)
        {
            // TODO
            throw new NotImplementedException();
        }

        // Returns the character in 'allCharacters' that is closest to 'character' using the specified 'strategy'
        // If two characters are tied to the closest distance, return the character that appears last in the array 
        public static Character FindCharacterClosestTo(Character character, Character[] allCharacters, DistanceStrategy strategy)
        {
            // TODO
            throw new NotImplementedException();
        }
    }
}