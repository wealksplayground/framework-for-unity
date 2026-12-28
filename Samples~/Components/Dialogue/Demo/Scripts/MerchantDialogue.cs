using System;
using WealksPlayground.Components.Dialogue.Runtime;

namespace WealksPlayground.Components.Dialogue.Samples {
    /// <summary>Connects the names of the dialogue with the money and the items of the player.</summary>
    public class MerchantDialogue : DialogueComponent {
        private const int POTION_PRICE = 10;

        // Public properties
        public event Action InventoryChanged;
        public int Gold { get; private set; } = 25;
        public int Potions { get; private set; }

        #region Private methods
        protected override void RegisterBindings() {
            Registry.RegisterFunction("Gold", _ => Gold);
            Registry.RegisterEvent("GiveItem", GiveItem);
        }

        private void GiveItem(DialogueArguments arguments) {
            if (!arguments.TryGet<string>("item", out var item) || item != "Potion" || !arguments.TryGet<int>("amount", out var amount))
                return;

            Potions += amount;
            Gold -= amount * POTION_PRICE;
            InventoryChanged?.Invoke();
        }
        #endregion
    }
}
