using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Drafts.Inventory
{
    /// <summary>Inventory with finite slots. Can Favorite item to reserve the slot.
    /// Favorited slots will show "Item x0" instead of removing the item from the slot.</summary>
    [Serializable]
    public class SlotInventory<T> : IReadOnlyList<Slot<T>>, INotifyCollectionChanged
    {
        [SerializeField] private List<Slot<T>> slots;
        public Func<T, int> GetStackSize = _ => int.MaxValue;

        public IReadOnlyList<ISlot> Slots => slots;
        public Slot<T> this[int index] => slots[index];

        public event Action<T, int> OnItemChanged;
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public SlotInventory(IEnumerable<Slot<T>> items, Func<T, int> getMaxStack = null)
        {
            slots = new(items);
            GetStackSize = getMaxStack ?? GetStackSize;
        }

        public SlotInventory(int slotCount, Func<T, int> getMaxStack = null)
        {
            slots = new List<Slot<T>>(slotCount);
            for (var i = 0; i < slotCount; i++)
                slots.Add(new Slot<T>());

            GetStackSize = getMaxStack ?? GetStackSize;
        }

        public int Add(T item, int count = 1)
        {
            if (count < 0) return Remove(item, -count);
            if (item == null) throw new ArgumentNullException(nameof(item));

            var stackSize = GetStackSize(item);
            if (stackSize <= 0) return count;

            var remaining = count;

            // Fill existing stacks
            foreach (var slot in slots)
            {
                if (remaining <= 0) break;
                if (slot.Item == null || !slot.Item.Equals(item)) continue;

                var delta = Math.Min(stackSize - slot.Amount, remaining);
                slot.Amount += delta;
                remaining -= delta;
            }

            // Fill empty slots
            foreach (var slot in slots)
            {
                if (remaining <= 0) break;
                if (slot.Amount != 0 || slot.Favorite) continue;

                var delta = Math.Min(stackSize, remaining);
                slot.Item = item;
                slot.Amount = delta;
                remaining -= delta;
            }

            var totalAdded = count - remaining;
            if (totalAdded != 0) OnItemChanged?.Invoke(item, totalAdded);
            return remaining;
        }

        public int Remove(T item, int count = 1)
        {
            if (count < 0) return Add(item, -count);
            if (item == null) throw new ArgumentNullException(nameof(item));

            var remaining = count;

            foreach (var slot in slots)
            {
                if (remaining <= 0) break;
                if (slot.Item == null || !slot.Item.Equals(item)) continue;

                var delta = Math.Min(slot.Amount, remaining);
                slot.Amount -= delta;
                remaining -= delta;

                if (slot.Amount == 0 && !slot.Favorite)
                    slot.Item = default;
            }

            var totalRemoved = count - remaining;
            if (totalRemoved != 0) OnItemChanged?.Invoke(item, -totalRemoved);
            return remaining;
        }

        public bool Use(T item, int amount = 1)
        {
            if (Count(item) < amount) return false;
            Remove(item, amount);
            return true;
        }

        public int Count(T item)
        {
            var total = 0;
            foreach (var slot in slots)
                if (slot.Item != null && slot.Item.Equals(item))
                    total += slot.Amount;
            return total;
        }

        public int Fits(T item)
        {
            var stackSize = GetStackSize(item);
            var total = 0;

            foreach (var slot in slots)
            {
                if (slot.Amount == 0) total += stackSize;
                else if (slot.Item.Equals(item)) total += (stackSize - slot.Amount);
            }

            return total;
        }

        public bool Contains(T item) => Count(item) > 0;

        public int Length
        {
            get => slots.Count;
            set {
                if (value == slots.Count) return;

                if (value < slots.Count)
                    for (var i = slots.Count - 1; i >= value; i--)
                    {
                        if (slots[i].Amount > 0) throw new InvalidOperationException("Cannot remove non-empty slots.");
                        slots.RemoveAt(i);
                    }
                else
                    while (slots.Count < value)
                        slots.Add(new Slot<T>());

                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            }
        }

        public void Clear(bool clearFavorites = false)
        {
            foreach (var slot in slots)
            {
                slot.Amount = 0;
                if (clearFavorites) slot.Favorite = false;
                if (!slot.Favorite) slot.Item = default;
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public void Sort(Comparer<Slot<T>> comparer, bool executeUpdate) => throw new NotImplementedException();

        public IEnumerator<Slot<T>> GetEnumerator() => slots.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => slots.GetEnumerator();
        int IReadOnlyCollection<Slot<T>>.Count => slots.Count;
    }
}