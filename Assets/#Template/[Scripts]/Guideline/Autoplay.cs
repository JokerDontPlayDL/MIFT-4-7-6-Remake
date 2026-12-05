using UnityEngine;
using UnityEngine.UI;

namespace DancingLineFanmade.Guideline
{
    [DisallowMultipleComponent, RequireComponent(typeof(Toggle))]
    public class Autoplay : MonoBehaviour
    {
        private GuidelineManager guidelineManager;
        private Toggle toggle;

        private void Start()
        {
            toggle = GetComponent<Toggle>();
#if !UNITY_EDITOR
            gameObject.SetActive(false);
            toggle.isOn = false;
            return;
#endif
            guidelineManager = FindObjectOfType<GuidelineManager>().GetComponent<GuidelineManager>();
            if (!guidelineManager.guidelineTapHolder)
            {
                gameObject.SetActive(false);
                toggle.isOn = false;
            }
        }

        public void SetAutoplay(bool use)
        {
            guidelineManager.SetAutoplay(use);
        }
    }
}