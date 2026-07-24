using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

namespace Drafts.Inventory
{
    /// <summary>Inventory with infinite slots. Can Favorite item to reserve the slot.
    /// Favorited slots will show "Item x0" instead of removing the item from the slot.</summary>
    [Serializable]
    public class ListInventory<T> : IReadOnlyList<Slot<T>>, INotifyCollectionChanged
    {
        [SerializeField] private List<Slot<T>> slots = new();
        public Func<T, int> GetStackSize = _ => int.MaxValue;

        public IReadOnlyList<ISlot> Slots => slots;
        public Slot<T> this[int index] => slots[index];
        public event Action<T, int> OnItemChanged;
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public ListInventory(Func<T, int> getMaxStack = null) => GetStackSize = getMaxStack ?? GetStackSize;
        public ListInventory(IEnumerable<Slot<T>> items, Func<T, int> getMaxStack = null) : this(getMaxStack) => slots = new(items);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ItemIndex(T item)
        {
            for (var i = 0; i < slots.Count; i++)
                if (slots[i].Item?.Equals(item) ?? false)
                    return i;
            return -1;
        }

        /// <summary>Return the leftover amount that could not be inserted.</summary>
        public int Add(T item, int count = 1)
        {
            if (count < 0) return Remove(item, -count);
            if (item == null) throw new ArgumentNullException(nameof(item));

            var stackSize = GetStackSize(item);
            if (stackSize <= 0) return count;

            var index = ItemIndex(item);

            if (index < 0)
            {
                var s = new Slot<T>(item);
                slots.Add(s);
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add, s, slots.Count - 1));
                index = slots.Count - 1;
            }

            var slot = slots[index];
            var delta = Math.Min(stackSize - slot.Amount, count);
            slot.Amount += delta;

            if (delta != 0) OnItemChanged?.Invoke(item, delta);
            return count - delta;
        }

        /// <summary>Return the leftover amount that could not be removed.</summary>
        public int Remove(T item, int count = 1)
        {
            if (count < 0) return Add(item, -count);
            if (item == null) throw new ArgumentNullException(nameof(item));

            var index = ItemIndex(item);
            if (index < 0) return count;
            var slot = slots[index];

            var delta = Math.Min(slot.Amount, count);
            slot.Amount -= delta;

            if (slot.Amount == 0 && !slot.Favorite)
            {
                slots.RemoveAt(index);
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Remove, slot, index));
            }

            if (delta != 0) OnItemChanged?.Invoke(item, -delta);
            return count - delta;
        }

        /// <summary>If Count >= amount, return true and remove items from inventory.</summary>
        public bool Use(T item, int amount = 1)
        {
            if (Count(item) < amount) return false;
            Remove(item, amount);
            return true;
        }

        public int Count(T item) => slots[ItemIndex(item)]?.Amount ?? 0;
        public int Fits(T item) => GetStackSize(item) - Count(item);
        public bool Contains(T item) => Count(item) > 0;
        public int Length => slots.Count;

        public void Clear(bool clearFavorites = false)
        {
            for (var i = slots.Count - 1; i >= 0; i--)
            {
                slots[i].Amount = 0;
                if (clearFavorites || !slots[i].Favorite)
                    slots.RemoveAt(i);
            }

            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public void Sort(Comparer<Slot<T>> comparer, bool executeUpdate) => throw new NotImplementedException();

        public IEnumerator<Slot<T>> GetEnumerator() => slots.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => slots.GetEnumerator();
        int IReadOnlyCollection<Slot<T>>.Count => slots.Count;
    }
}