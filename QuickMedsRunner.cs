using System;
using UnityEngine;

namespace QuickMeds
{
    /// <summary>
    /// IL2CPP MonoBehaviour host for the delayed per-medicine catalogue binding.
    /// </summary>
    public sealed class QuickMedsRunner : MonoBehaviour
    {
        public QuickMedsRunner(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            try
            {
                Plugin.TryBindMedicineSettingsWhenReady();
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError($"QuickMeds: runner update failed.\n{ex}");
            }
        }
    }
}
