using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace Drafts.Inventory
{
    /// <summary>Reflect the current amount of a given item in on inventory. OnRemove and OnChange are called too.</summary>
    [Serializable, Obsolete]
    public class MirrorItem<T> : ISlot, IDisposable
    {
        SlotInventory<T> Inventory { get; }

        [SerializeField] private T item;
        [SerializeField] private int amount;

        object ISlot.Item => Item;
        public bool Favorite => false;
        public event Action<object> OnItemChanged;
        public event Action<int> OnAmountChanged;
        public event Action<bool> OnFavoriteChanged;

        public T Item
        {
            get => item;
            set
            {
                item = value;
                OnItemChanged?.Invoke(value);
                Amount = item == null ? 0 : Inventory.Count(item);
            }
        }

        public int Amount
        {
            get => amount;
            private set
            {
                amount = value;
                OnAmountChanged?.Invoke(value);
            }
        }

        public MirrorItem([NotNull] SlotInventory<T> inventory, T item = default)
        {
            Inventory = inventory;
            Inventory.OnItemChanged += Mirror;
            Item = item;
        }

        public void Dispose() => Inventory.OnItemChanged -= Mirror;

        private void Mirror(T i, int delta)
        {
            if (i.Equals(item)) Amount += delta;
        }
    }
}