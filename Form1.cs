using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Injector
{
    public partial class Form1 : Form
    {
        // DLL Injection için gerekli WinAPI fonksiyonları
        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        const uint MEM_COMMIT = 0x00001000;
        const uint MEM_RESERVE = 0x00002000;
        const uint PAGE_READWRITE = 4;

        public Form1()
        {
            InitializeComponent();
            RefreshProcesses();
        }

        private void RefreshProcesses()
        {
            cmbProcesses.Items.Clear();
            Process[] processes = Process.GetProcesses();
            foreach (Process p in processes)
            {
                if (!string.IsNullOrEmpty(p.MainWindowTitle))
                {
                    cmbProcesses.Items.Add($"{p.ProcessName}.exe ({p.Id})");
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshProcesses();
        }

        private void btnAddDll_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "DLL Dosyaları (*.dll)|*.dll" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lstDlls.Items.Add(ofd.FileName);
            }
        }

        private void btnInject_Click(object sender, EventArgs e)
        {
            if (cmbProcesses.SelectedItem == null || lstDlls.Items.Count == 0)
            {
                MessageBox.Show("Lütfen bir işlem ve en az bir DLL seçin.");
                return;
            }

            string selected = cmbProcesses.SelectedItem.ToString();
            int pid = int.Parse(selected.Substring(selected.LastIndexOf('(') + 1).TrimEnd(')'));

            // ListBox'taki seçili DLL'i al (veya ilkini)
            string dllPath = lstDlls.SelectedItem?.ToString() ?? lstDlls.Items[0].ToString();

            if (InjectDLL(pid, dllPath))
                MessageBox.Show("Enjeksiyon Başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Enjeksiyon Başarısız oldu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool InjectDLL(int pid, string dllPath)
        {
            IntPtr hProcess = OpenProcess(PROCESS_ALL_ACCESS, false, pid);
            if (hProcess == IntPtr.Zero) return false;

            IntPtr loadLibAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
            uint size = (uint)((dllPath.Length + 1) * Marshal.SizeOf(typeof(char)));
            IntPtr allocMem = VirtualAllocEx(hProcess, IntPtr.Zero, size, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);

            if (allocMem == IntPtr.Zero) return false;

            bool writeResult = WriteProcessMemory(hProcess, allocMem, Encoding.Default.GetBytes(dllPath), size, out _);
            if (!writeResult) return false;

            IntPtr threadResult = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibAddr, allocMem, 0, IntPtr.Zero);
            return threadResult != IntPtr.Zero;
        }
    }
}