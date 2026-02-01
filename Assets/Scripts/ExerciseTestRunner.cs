using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSharpExercises
{
    public class ExerciseTestRunner
    {
        public void Run()
        {
            // Define the tests in the same order they are declared in this file
            List<Action> tests = new List<Action>
            {
                TestMoveHorizontal,
                TestMoveVertical,
                TestTeleport,
                TestIsAlive,
                TestGetRelativeHealth,
                TestDamage,
                TestHeal,
                TestHasAnyEffects,
                TestHasAllEffects,
                TestAddEffects,
                TestRemoveEffects,
                TestGetCharacterWithTheMostHealth,
                TestGetCharactersWithEffect,
                TestGetNamesOfCharactersWithImmunity,
                TestFindCharacterClosestTo
            };

            int total = tests.Count;
            int successCount = 0;

            try
            {
                foreach (Action test in tests)
                {
                    try
                    {
                        // Execute the test; any assertion failure or NotImplementedException will throw
                        test();
                        successCount++;
                    }
                    catch (Exception e)
                    {
                        // Report failure (Assert or NotImplementedException)
                        Debug.LogError($"{test.Method.Name} failed: {e.Message ?? e.GetType().Name}");
                    }
                }
            }
            finally
            {
                // Always report summary line
                Debug.Log($"Successful tests: {successCount} out of {total}");
            }
        }

        public void TestMoveHorizontal()
        {
            // Verifies that horizontal movement updates only the X coordinate
            // and leaves Y unchanged; negative values move to the left (decrease X)
            Character c = new Character("c", 0, 0);

            // Move right
            c.MoveHorizontal(5);
            Assert.AreEqual(5, c.Position.X, "MoveHorizontal should increase X by 5 from 0 to 5 while moving right");
            Assert.AreEqual(0, c.Position.Y, "MoveHorizontal should not change Y when moving horizontally");

            // Move left
            c.MoveHorizontal(-3);
            Assert.AreEqual(2, c.Position.X, "MoveHorizontal should decrease X by 3 from 5 to 2 when moving left");
            Assert.AreEqual(0, c.Position.Y, "MoveHorizontal should leave Y unchanged after horizontal movement");

        }

        public void TestMoveVertical()
        {
            // Verifies that vertical movement updates only the Y coordinate
            // and leaves X unchanged; negative values move down (decrease Y)
            Character c = new Character("c", 1, -2);

            // Move up
            c.MoveVertical(4);
            Assert.AreEqual(1, c.Position.X, "MoveVertical should not change X when moving vertically");
            Assert.AreEqual(2, c.Position.Y, "MoveVertical should increase Y by 4 from -2 to 2 when moving up");

            // Move down
            c.MoveVertical(-7);
            Assert.AreEqual(1, c.Position.X, "MoveVertical should keep X unchanged after vertical movement");
            Assert.AreEqual(-5, c.Position.Y, "MoveVertical should decrease Y by 7 from 2 to -5 when moving down");

        }

        public void TestTeleport()
        {
            // Verifies teleport sets both coordinates exactly to the provided values
            Character c = new Character("c", -3, 6);

            c.Teleport(9, -2);
            Assert.AreEqual(9, c.Position.X, "Teleport should set X exactly to the target value (expected 9)");
            Assert.AreEqual(-2, c.Position.Y, "Teleport should set Y exactly to the target value (expected -2)");

            c.Teleport(4, 12);
            Assert.AreEqual(4, c.Position.X, "Teleport should overwrite X with the new value (expected 4)");
            Assert.AreEqual(12, c.Position.Y, "Teleport should overwrite Y with the new value (expected 12)");

        }

        public void TestIsAlive()
        {
            // Verifies that a character is alive while Health > 0 and not alive at 0
            Character c = new Character("c", new Position(0, 0), 50);
            Assert.IsTrue(c.IsAlive(), "Character should be alive while Health > 0 (initially 50)");

            c.Damage(50);
            Assert.IsFalse(c.IsAlive(), "Character should not be alive when Health reaches 0 after Damage");
        }

        public void TestGetRelativeHealth()
        {
            // Verifies relative health ratio calculations at full, half, partial, and zero health
            Character c = new Character("c", new Position(0, 0), 90);
            Assert.AreEqual(1.0, c.GetRelativeHealth(), "Relative health should be 1.0 at full health");

            c.Damage(45);
            Assert.AreEqual(0.5, c.GetRelativeHealth(), "Relative health should be 0.5 after taking half of max health as damage");

            c.Heal(15);
            Assert.AreEqual(2.0 / 3.0, c.GetRelativeHealth(), "Relative health should reflect current health ratio (expected 0.666 with health at 60/90)");

            // Over damage to ensure health and relative health are never negative
            c.Damage(1000);
            Assert.AreEqual(0.0, c.GetRelativeHealth(), "Relative health should not go below 0.0 even with excessive damage");
        }

        public void TestDamage()
        {
            Character c = new Character("c", new Position(0, 0));

            // Positive damage returns true
            Assert.IsTrue(c.Damage(30), "Damage should return true for positive damage values if there was health remaining");
            Assert.AreEqual(70, c.Health, "Health should reduce by the damage amount from 100 to 70");

            // Negative damage is ignored
            Assert.IsFalse(c.Damage(-10), "Damage should ignore negative damage values and return false");
            Assert.AreEqual(70, c.Health, "Health should remain unchanged when negative damage is attempted");

            // Health never goes negative
            Assert.IsTrue(c.Damage(1000), "Damage should allow lethal damage and return true");
            Assert.AreEqual(0, c.Health, "Health should never go below 0 even after excessive damage");
            
            // Damage at 0 Health is ignored
            Assert.IsFalse(c.Damage(1000), "Damage once the character is dead should return false");
            Assert.AreEqual(0, c.Health, "Health should never go below 0");
        }

        public void TestHeal()
        {
            // Verifies Heal rejects negative amounts, does nothing at full health,
            // clamps to MaxHealth, and cannot heal a dead character
            Character c = new Character("c", new Position(0, 0));

            // Negative healing is ignored
            Assert.IsFalse(c.Heal(-10), "Heal should ignore negative healing amounts and return false");
            Assert.AreEqual(100, c.Health, "Health should remain at 100 when negative healing is attempted");

            // Healing a full health character returns false
            Assert.IsFalse(c.Heal(10), "Heal should return false when already at full health");
            Assert.AreEqual(100, c.Health, "Health should remain at max when healing at full health");

            c.Damage(30);

            // Health never exceeds max health by healing
            Assert.IsTrue(c.Heal(1000), "Heal should return true when healing a damaged, alive character");
            Assert.AreEqual(100, c.Health, "Health should be clamped to max health when over-healed");

            c.Damage(1000);

            // Healing a dead character returns false
            Assert.IsFalse(c.Heal(10), "Heal should return false for dead characters (health 0)");
            Assert.AreEqual(0, c.Health, "Healing a dead character should not change health");
        }

        public void TestHasAnyEffects()
        {
            Character c = new Character("c", new Position(0, 0));

            // Verifies that at least one of the provided flags is active when present
            // Initially no effects
            Assert.IsFalse(c.HasAnyEffects(CharacterEffects.Burning | CharacterEffects.Frozen), "No effects set yet, HasAnyEffects should be false");

            // Add one effect and test combinations
            c.AddEffects(CharacterEffects.Burning); // setup
            Assert.IsTrue(c.HasAnyEffects(CharacterEffects.Burning), "HasAnyEffects should be true when at least one requested effect (Burning) is active");
            Assert.IsTrue(c.HasAnyEffects(CharacterEffects.Burning | CharacterEffects.Frozen), "HasAnyEffects should be true when one of the requested effects is active");
            Assert.IsFalse(c.HasAnyEffects(CharacterEffects.Frozen | CharacterEffects.Paralyzed), "HasAnyEffects should be false when none of the requested effects are active");

            // Add another and test again
            c.AddEffects(CharacterEffects.Frozen); // setup
            Assert.IsTrue(c.HasAnyEffects(CharacterEffects.Frozen), "HasAnyEffects should be true after adding Frozen");
            Assert.IsTrue(c.HasAnyEffects(CharacterEffects.Paralyzed | CharacterEffects.Frozen), "HasAnyEffects should be true when at least one (Frozen) is active among requested flags");
        }

        public void TestHasAllEffects()
        {
            Character c = new Character("c", new Position(0, 0));

            // Verifies that all specified flags must be active to return true
            // No effects active yet
            Assert.IsFalse(c.HasAllEffects(CharacterEffects.Burning), "HasAllEffects should be false when no effects are active");

            // Add Burning and Frozen
            c.AddEffects(CharacterEffects.Burning | CharacterEffects.Frozen); // setup
            Assert.IsTrue(c.HasAllEffects(CharacterEffects.Burning), "HasAllEffects should be true when Burning is active");
            Assert.IsTrue(c.HasAllEffects(CharacterEffects.Frozen), "HasAllEffects should be true when Frozen is active");
            Assert.IsTrue(c.HasAllEffects(CharacterEffects.Burning | CharacterEffects.Frozen), "HasAllEffects should be true only when all requested effects are active");
            Assert.IsFalse(c.HasAllEffects(CharacterEffects.Burning | CharacterEffects.Frozen | CharacterEffects.Paralyzed), "HasAllEffects should be false if any requested effect (Paralyzed) is not active");
        }

        public void TestAddEffects()
        {
            // Verifies adding non-immune effects, redundant effects, and immunities
            Character c = new Character("c", new Position(0, 0), 100,
                CharacterEffects.Poisoned | CharacterEffects.Paralyzed);

            // Add a single non-immune effect
            Assert.IsTrue(c.AddEffects(CharacterEffects.Burning), "AddEffects should return true when adding a new non-immune effect");
            Assert.AreEqual(CharacterEffects.Burning, c.ActiveEffects, "ActiveEffects should contain only the newly added Burning effect");

            // Adding the same effect again should return false and not change
            Assert.IsFalse(c.AddEffects(CharacterEffects.Burning), "AddEffects should return false when adding an already active effect");
            Assert.AreEqual(CharacterEffects.Burning, c.ActiveEffects, "ActiveEffects should not change when adding a duplicate effect");

            // Attempt to add a mix of immune and non-immune
            Assert.IsTrue(c.AddEffects(CharacterEffects.Frozen | CharacterEffects.Paralyzed), "AddEffects should return true if at least one non-immune effect (Frozen) is added");
            // Paralyzed should be ignored due to immunity; Frozen should be added
            Assert.AreEqual(CharacterEffects.Burning | CharacterEffects.Frozen, c.ActiveEffects, "ActiveEffects should include Frozen and keep Burning; Paralyzed is ignored due to immunity");

            // Adding only immune effects should return false and not change
            Assert.IsFalse(c.AddEffects(CharacterEffects.Poisoned | CharacterEffects.Paralyzed), "AddEffects should return false when trying to add only immune effects");
            Assert.AreEqual(CharacterEffects.Burning | CharacterEffects.Frozen, c.ActiveEffects, "ActiveEffects should remain unchanged when only immune effects are requested");
        }

        public void TestRemoveEffects()
        {
            // Verifies removal: return values and resulting active effects
            Character c = new Character("c", new Position(0, 0));

            // Seed effects
            c.AddEffects(CharacterEffects.Burning | CharacterEffects.Frozen | CharacterEffects.Frightened); // setup

            // Remove one existing effect
            Assert.IsTrue(c.RemoveEffects(CharacterEffects.Frozen), "RemoveEffects should return true when removing an active effect");
            Assert.AreEqual(CharacterEffects.Burning | CharacterEffects.Frightened, c.ActiveEffects, "ActiveEffects should no longer include Frozen after removal");

            // Removing an effect not present should return false and keep state
            Assert.IsFalse(c.RemoveEffects(CharacterEffects.Paralyzed), "RemoveEffects should return false when removing an effect that is not active");
            Assert.AreEqual(CharacterEffects.Burning | CharacterEffects.Frightened, c.ActiveEffects, "ActiveEffects should remain unchanged when removing a non-active effect");

            // Remove multiple where one exists
            Assert.IsTrue(c.RemoveEffects(CharacterEffects.Frightened | CharacterEffects.Blinded), "RemoveEffects should return true when at least one requested effect (Frightened) is removed");
            Assert.AreEqual(CharacterEffects.Burning, c.ActiveEffects, "ActiveEffects should only have Burning after removing Frightened");

            // Remove last
            Assert.IsTrue(c.RemoveEffects(CharacterEffects.Burning), "RemoveEffects should return true when removing the last active effect");
            Assert.AreEqual(CharacterEffects.None, c.ActiveEffects, "ActiveEffects should be None after removing the last effect");

            // Removing from empty should return false
            Assert.IsFalse(c.RemoveEffects(CharacterEffects.Burning), "RemoveEffects should return false when trying to remove from an empty set of active effects");
        }

        public void TestGetCharacterWithTheMostHealth()
        {
            // Verifies selection of the character with highest current health and tie-breaking by first occurrence
            Character[] emptyArr = new Character[0];
            Assert.AreEqual(null, GameplayUtilities.GetCharacterWithTheMostHealth(emptyArr), "GetCharacterWithTheMostHealth should return null for an empty array");
            
            Character a = new Character("a", new Position(0, 0), 100);
            Character b = new Character("b", new Position(0, 0), 150);
            Character c = new Character("c", new Position(0, 0), 180);

            Character[] arr = { a, b, c };

            Assert.AreEqual(c, GameplayUtilities.GetCharacterWithTheMostHealth(arr), "GetCharacterWithTheMostHealth should return the character with highest current health (expected c)");

            // Adjust health: a=70, b=150, c=90
            a.Damage(30);
            c.Damage(90);

            Assert.AreEqual(b, GameplayUtilities.GetCharacterWithTheMostHealth(arr), "After adjusting health, expected b to have the most health");

            // Force a tie between a and c at 90 -> first in array wins (c is currently 90, make a 90 and make b 80)
            a.Heal(20);
            b.Damage(70);

            // First occurrence wins (a)
            Assert.AreEqual(a, GameplayUtilities.GetCharacterWithTheMostHealth(arr), "On tie for highest health, the first occurrence in the array should be returned (expected a)");
        }

        public void TestGetCharactersWithEffect()
        {
            // Verifies exact-match filtering of active effects, including None
            Character[] emptyArr = new Character[0];
            Character[] res0 = GameplayUtilities.GetCharactersWithEffect(emptyArr, CharacterEffects.Burning);
            Assert.AreEqual(0, res0.Length, "GetCharactersWithEffect should return empty when input array is empty");
            
            Character a = new Character("a", new Position(0, 0));
            Character b = new Character("b", new Position(0, 0));
            Character c = new Character("c", new Position(0, 0));

            // a: Burning
            a.AddEffects(CharacterEffects.Burning);
            // b: Burning | Frozen
            b.AddEffects(CharacterEffects.Burning | CharacterEffects.Frozen);
            // c: None

            Character[] arr = { a, b, c };

            // Exact match: Burning -> a and b
            Character[] res1 = GameplayUtilities.GetCharactersWithEffect(arr, CharacterEffects.Burning);
            Assert.AreEqual(2, res1.Length, "Filtering by Burning should return exactly two characters");
            Assert.AreEqual(a, res1[0], "First result for Burning should be character a");
            Assert.AreEqual(b, res1[1], "Second result for Burning should be character b");

            // Exact match: None -> all characters
            Character[] res2 = GameplayUtilities.GetCharactersWithEffect(arr, CharacterEffects.None);
            Assert.AreEqual(3, res2.Length, "Filtering by None should return all characters");
            Assert.AreEqual(a, res1[0], "First result index check for None case should align with array order (a)");
            Assert.AreEqual(b, res1[1], "Second result index check for None case should align with array order (b)");
            Assert.AreEqual(c, res2[2], "Third result for None case should be character c");

            // Exact match: Burning|Frozen -> only b
            Character[] res3 = GameplayUtilities.GetCharactersWithEffect(arr, CharacterEffects.Burning | CharacterEffects.Frozen);
            Assert.AreEqual(1, res3.Length, "Filtering by Burning|Frozen should return exactly one character");
            Assert.AreEqual(b, res3[0], "Only character b should match Burning|Frozen exactly");
        }

        public void TestGetNamesOfCharactersWithImmunity()
        {
            // Verifies filtering by characters that have any of the given immunities; None selects characters with no immunities
            Character[] emptyArr = new Character[0];
            string[] names0 = GameplayUtilities.GetNamesOfCharactersWithImmunity(emptyArr, CharacterEffects.Burning);
            Assert.AreEqual(0, names0.Length, "GetNamesOfCharactersWithImmunity should return empty for an empty input array");
            
            Character a = new Character("a", new Position(0, 0));
            Character b = new Character("b", new Position(0, 0), 100, CharacterEffects.Burning | CharacterEffects.Frozen);
            Character c = new Character("c", new Position(0, 0), 100, CharacterEffects.Poisoned);
            Character d = new Character("d", new Position(0, 0), 100, CharacterEffects.Paralyzed | CharacterEffects.Frightened);
            Character[] arr = { a, b, c, d };

            // Any of Burning or Poisoned -> b and c (order preserved)
            string[] names1 = GameplayUtilities.GetNamesOfCharactersWithImmunity(arr, CharacterEffects.Burning | CharacterEffects.Poisoned);
            Assert.AreEqual(2, names1.Length, "Filtering by Burning|Poisoned immunities should return two characters");
            Assert.AreEqual("b", names1[0], "First name should be 'b' when filtering by Burning|Poisoned");
            Assert.AreEqual("c", names1[1], "Second name should be 'c' when filtering by Burning|Poisoned");

            // None -> only characters with no immunities -> a
            string[] names2 = GameplayUtilities.GetNamesOfCharactersWithImmunity(arr, CharacterEffects.None);
            Assert.AreEqual(1, names2.Length, "Filtering by None immunity should return only characters with no immunities");
            Assert.AreEqual("a", names2[0], "Only 'a' has no immunities and should be returned for None");

            // A flag that nobody has -> empty
            string[] names3 = GameplayUtilities.GetNamesOfCharactersWithImmunity(arr, CharacterEffects.Blinded);
            Assert.AreEqual(0, names3.Length, "Filtering by an immunity that nobody has should return an empty list");
        }

        public void TestFindCharacterClosestTo()
        {
            // Verifies closest search under Euclidean and Manhattan strategies with tie-breaking by first occurrence
            Character[] emptyArr = new Character[0];
            Assert.AreEqual(null, GameplayUtilities.FindCharacterClosestTo(null, emptyArr, DistanceStrategy.Euclidean), "FindCharacterClosestTo should return null for empty candidate list");
            
            Character origin = new Character("o", new Position(0, 0));
            Character a = new Character("a", new Position(3, 4)); // Euclidean distance 5, Manhattan 7
            Character b = new Character("b", new Position(1, 1)); // Euclidean ~1.414, Manhattan 2
            Character c = new Character("c", new Position(-2, 0)); // Euclidean 2, Manhattan 2
            Character d = new Character("d", new Position(0, -3)); // Euclidean 3, Manhattan 3
            Character[] arr = { a, b, c, d };

            // Euclidean: b is closest
            Character closestE = GameplayUtilities.FindCharacterClosestTo(origin, arr, DistanceStrategy.Euclidean);
            Assert.AreEqual(b, closestE, "Under Euclidean distance, character b should be closest to origin");

            // Manhattan: tie between b (2) and c (2) -> expect last occurrence (c)
            Character closestM = GameplayUtilities.FindCharacterClosestTo(origin, arr, DistanceStrategy.Manhattan);
            Assert.AreEqual(c, closestM, "Under Manhattan distance, tie should be broken by last occurrence; expected c");
        }
    }

    public static class Assert
    {
        public static void IsTrue(bool condition, string message = null)
        {
            if (!condition)
            {
                throw new Exception(message ?? "Expected true but was false");
            }
        }

        public static void IsFalse(bool condition, string message = null)
        {
            if (condition)
            {
                throw new Exception(message ?? "Expected false but was true");
            }
        }

        public static void AreEqual<T>(T expected, T actual, string message = null)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new Exception(message ?? ("AreEqual failed. Expected: " + expected + ", Actual: " + actual));
            }
        }
    }
}