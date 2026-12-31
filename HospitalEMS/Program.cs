using System;
using System.Windows.Forms;

namespace HospitalEMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DataStore.Load();

            while (true)
            {
                Form main;
                using (var login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;

                    if (login.IsAdmin)
                        main = new frmAdmin(login.LoggedInAdmin);
                    else
                        main = new frmEmployee(login.LoggedInEmployee);
                }

                Application.Run(main);

                bool wantsLogout =
                    (main is frmAdmin admin && admin.LogoutRequested) ||
                    (main is frmEmployee employee && employee.LogoutRequested);

                main.Dispose();

                if (!wantsLogout)
                    return;
            }
        }
    }
}
