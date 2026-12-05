#region "Library"

using System;
using System.Windows.Forms;
using PS3Lib;

#endregion

namespace DownCraft
{
    public class Functions
    {
        public PS3API PS3 = new PS3API();

        public string DefaultName; //Backup of the PSN Name

        #region "Connect & Attach"

        public void Connect()
        {
            if (MessageBox.Show("Press 'YES' for HEN & CCAPI and press 'NO' for TMAPI", "DownCraft Premium", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                PS3.ChangeAPI(SelectAPI.ControlConsole);
            }
            else
            {
                PS3.ChangeAPI(SelectAPI.TargetManager);
            }

            try
            {
                if (PS3.ConnectTarget())
                {
                    MessageBox.Show("Connected to PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    try
                    {
                        if (PS3.AttachProcess())
                        {
                            MessageBox.Show("Attached to PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DefaultName = PS3.Extension.ReadString(0x3000AD34); //////NAME SLOT OF MINECRAFT

                            if (DefaultName == "")
                            {
                                DefaultName = PS3.Extension.ReadString(0x3000ABA4); //name of profils player
                            }
                        }
                        else
                        {
                            MessageBox.Show("Client Not Attached To PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Unknow Error, Bot Attached To PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Not Connected to PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unknow Error Not Connected to PS3 !", "DownCraft Premium", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Disconnect()
        {
            PS3.DisconnectTarget();
        }

        #endregion

    }
}
