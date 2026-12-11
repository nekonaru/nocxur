using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Nocxur.Data;
using Nocxur.Save;
using Nocxur.UI;

namespace Nocxur.Presentation
{
    // Boot scene: apply stored settings (language, FPS cap) then hand off to
    // the main menu. The night purple background acts as the splash color.
    public sealed class BootController : MonoBehaviour
    {
        private IEnumerator Start()
        {
            var db = Resources.Load<GameDatabase>("GameDatabase");
            if (db == null) db = BalanceFactory.CreateDatabase();
            var save = SaveSystem.Load();
            Localization.CurrentLang = save.settings.lang;
            Application.targetFrameRate = save.settings.fpsCap > 0 ? save.settings.fpsCap : 60;
            QualitySettings.vSyncCount = 0;
            yield return new WaitForSeconds(0.4f);
            SceneManager.LoadScene("MainMenu");
        }
    }
}
