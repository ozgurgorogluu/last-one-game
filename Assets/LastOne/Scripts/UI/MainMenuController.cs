using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace LastOne
{
    /// <summary>
    /// Main-menu navigation and prototype network entry points.
    /// Quick Match currently joins the configured Unity Transport endpoint;
    /// production matchmaking/private rooms/tournaments are not implemented yet.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject modesPanel;
        [SerializeField] private GameObject privateRoomPanel;

        [Header("Status")]
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private TMP_InputField roomCodeInput;

        [Header("Network")]
        [SerializeField] private LastOneNetworkBootstrap networkBootstrap;
        [SerializeField] private Button quickMatchButton;
        [SerializeField] private Button hostTestButton;

        private void Awake()
        {
            ShowMain();
            if (quickMatchButton != null) quickMatchButton.interactable = NetworkManager.Singleton != null;
            if (hostTestButton != null) hostTestButton.interactable = NetworkManager.Singleton != null;
        }

        public void ShowMain()
        {
            SetPanels(mainPanel, false, false);
            SetStatus("SON HAYATTA KALAN KAZANIR");
        }

        public void ShowModes()
        {
            SetPanels(false, modesPanel, false);
            SetStatus("OYUN MODUNU SEÇ");
        }

        public void ShowPrivateRoom()
        {
            SetPanels(false, false, privateRoomPanel);
            SetStatus("ÖZEL ODALAR HENÜZ HAZIR DEĞİL");
        }

        public void StartQuickMatch()
        {
            if (networkBootstrap == null)
            {
                SetStatus("NETWORK BOOTSTRAP BAĞLANMAMIŞ");
                return;
            }

            SetStatus("SUNUCUYA BAĞLANILIYOR...");
            networkBootstrap.StartClient();
        }

        public void StartHostTest()
        {
            if (networkBootstrap == null)
            {
                SetStatus("NETWORK BOOTSTRAP BAĞLANMAMIŞ");
                return;
            }

            SetStatus("TEST HOST BAŞLATILIYOR...");
            networkBootstrap.StartHost();
        }

        public void RequestTournament()
        {
            SetStatus("TURNUVA SİSTEMİ GELİŞTİRİLİYOR");
        }

        public void JoinPrivateRoom()
        {
            string code = roomCodeInput != null ? roomCodeInput.text.Trim() : string.Empty;
            if (code.Length == 0)
            {
                SetStatus("ODA KODUNU GİR");
                return;
            }

            SetStatus("ÖZEL ODA KODU ALINDI: " + code + " — ODA SUNUCUSU HENÜZ AKTİF DEĞİL");
        }

        public void BackToMain()
        {
            ShowMain();
        }

        private void SetPanels(GameObject main, bool modes, bool privateRoom)
        {
            if (mainPanel != null) mainPanel.SetActive(main != null ? main : false);
            if (modesPanel != null) modesPanel.SetActive(modes);
            if (privateRoomPanel != null) privateRoomPanel.SetActive(privateRoom);
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null) statusLabel.text = message;
        }
    }
}
