using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;

namespace PowerControl
{
    public class PowerControlWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3361;

        [DllImport("user32.dll")]
        private static extern bool LockWorkStation();

        private static readonly string[] Actions =
        {
            "Sleep", "Hibernate", "Shutdown", "Restart", "Log off", "Lock"
        };

        [SkinControl(3)] protected GUIListControl actionList = null;
        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl statusLabel = null;

        public PowerControlWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\PowerControl.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            headerLabel.Label = "Power Control";
            actionList.Clear();
            for (int i = 0; i < Actions.Length; i++)
            {
                GUIListItem item = new GUIListItem(Actions[i]);
                item.ItemId = i;
                actionList.Add(item);
            }
            actionList.SelectedListItemIndex = 0;
            statusLabel.Label = "Select an action and press OK. BACK leaves the window.";
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                GUIListItem item = actionList.SelectedListItem;
                if (item == null || item.ItemId < 0 || item.ItemId >= Actions.Length)
                {
                    return;
                }
                string selected = Actions[item.ItemId];
                if (Confirm(selected))
                {
                    Execute(selected);
                }
            }
        }

        private bool Confirm(string selected)
        {
            GUIDialogYesNo dialog = (GUIDialogYesNo)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_YES_NO);
            if (dialog == null)
            {
                return false;
            }
            dialog.SetHeading("Power Control");
            dialog.SetLine(1, "Execute: " + selected + "?");
            dialog.SetLine(2, "This action affects the whole computer.");
            dialog.SetYesLabel("Yes");
            dialog.SetNoLabel("No");
            dialog.DoModal(GetID);
            return dialog.IsConfirmed;
        }

        private void Execute(string selected)
        {
            try
            {
                switch (selected)
                {
                    case "Sleep":
                        Application.SetSuspendState(PowerState.Suspend, false, false);
                        break;
                    case "Hibernate":
                        Application.SetSuspendState(PowerState.Hibernate, false, false);
                        break;
                    case "Shutdown":
                        System.Diagnostics.Process.Start("shutdown", "/s /t 0");
                        break;
                    case "Restart":
                        System.Diagnostics.Process.Start("shutdown", "/r /t 0");
                        break;
                    case "Log off":
                        System.Diagnostics.Process.Start("shutdown", "/l");
                        break;
                    case "Lock":
                        LockWorkStation();
                        break;
                }
                GUIPropertyManager.SetProperty("#PowerControl.LastAction", selected);
                GUIPropertyManager.SetProperty("#PowerControl.Status", selected + " executed.");
                statusLabel.Label = selected + " executed.";
            }
            catch (Exception error)
            {
                statusLabel.Label = selected + " failed: " + error.Message;
            }
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Power Control";
        }

        public string Description()
        {
            return "Sleep, hibernate, shutdown, restart, log off or lock the computer.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            MessageBox.Show("Use the plugin window to select a power action.");
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return false;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
