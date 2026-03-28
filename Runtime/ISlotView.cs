#if DRAFTS_DATAVIEW
using Drafts.DataView;
using UnityEngine;
using TMPro;
using UnityEngine.Events;

namespace Drafts.Inventory
{
    public class ISlotView : DataView<ISlot>
    {
        [SerializeField] private DataView.DataView itemView;
        [SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private GameObject favoriteIcon;
        public UnityEvent onAmountZero;
        public UnityEvent onAmountNotZero;

        protected override void Subscribe()
        {
            Data.OnItemChanged += itemView.TrySetData;
            Data.OnAmountChanged += countText.TrySetText;
            Data.OnFavoriteChanged += favoriteIcon.TrySetActive;
            Data.OnAmountChanged += UpdateAmount;

            itemView.TrySetData(Data.Item);
            countText.TrySetText(Data.Amount);
            favoriteIcon.TrySetActive(Data.Favorite);
            UpdateAmount(Data.Amount);
        }

        protected override void Unsubscribe()
        {
            Data.OnItemChanged -= itemView.TrySetData;
            Data.OnAmountChanged -= countText.TrySetText;
            Data.OnFavoriteChanged -= favoriteIcon.TrySetActive;
            Data.OnAmountChanged -= UpdateAmount;
            
            itemView.TrySetData(null);
            countText.TrySetText(0);
            favoriteIcon.TrySetActive(false);
            UpdateAmount(Data.Amount);itemView.TrySetData(null);
        }

        private void UpdateAmount(int amount)
        {
            countText.enabled = amount != 0;
            if (amount == 0)
                onAmountZero.Invoke();
            else onAmountNotZero.Invoke();
        }
    }
}
#endif