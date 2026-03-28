using UnityEngine;
using System;

namespace Drafts.Inventory
{
    public interface ISlot
    {
        object Item { get; }
        int Amount { get; }
        bool Favorite { get; }

        event Action<object> OnItemChanged;
        event Action<int> OnAmountChanged;
        event Action<bool> OnFavoriteChanged;
    }

    /// <summary>Slot containing item, count and favorite flag for IInventory.</summary>
    [Serializable]
    public class Slot<T> : ISlot
    {
        [SerializeField] private T item;
        [SerializeField] private int amount;
        [SerializeField] private bool favorite;

        public event Action<object> OnItemChanged;
        public event Action<int> OnAmountChanged;
        public event Action<bool> OnFavoriteChanged;

        object ISlot.Item => Item;
        public T Item { get => item; internal set { item = value; OnItemChanged?.Invoke(value); } }
        public int Amount { get => amount; internal set { amount = value; OnAmountChanged?.Invoke(value); } }
        public bool Favorite { get => favorite; internal set { favorite = value; OnFavoriteChanged?.Invoke(value); } }

        public Slot(T item = default, int amount = 0, bool favorite = false)
        {
            this.item = item;
            this.amount = amount;
            this.favorite = favorite;
        }
    }
}