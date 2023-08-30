using UnityEngine;
using UnityEngine.UI;

namespace AudioGrid
{
    /// <summary>
    /// Class to immediately change the colour of checkboxes on value change.
    /// </summary>
    public class AudioGridViewReference : MonoBehaviour
    {
        private static AudioGridView _audioGridView;
        private Toggle _toggle;

        void Awake()
        {
            // Find the AudioGridView (once)
            if (_audioGridView == null)
            {
                _audioGridView = FindObjectOfType<AudioGridView>(true);
                if (!_audioGridView)
                {
                    Debug.LogError("Could not find an AudioGridView - aborting toggle event bind!");
                    return;
                }
            }

            // Grab the toggle this script is attached to
            _toggle = GetComponent<Toggle>();
            if (!_toggle)
            {
                Debug.LogError("Could not find a toggle on this GameObject - aborting!");
                return;
            }

            // Bind the colour change onValueChanged listener to update the colour appropriately
            _toggle.onValueChanged.AddListener(delegate(bool arg0) { _audioGridView.UpdateCellColours(); });
        }
    }
}