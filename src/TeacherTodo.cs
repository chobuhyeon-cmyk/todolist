using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("교사용 할 일 목록")]
[assembly: AssemblyProduct("교사용 할 일 목록")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Program
{
    [STAThread]
    static void Main()
    {
        try
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TeacherTodo");
            Directory.CreateDirectory(dir);
            string page = Path.Combine(dir, "index.html");

            byte[] html;
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("index.html"))
            using (MemoryStream m = new MemoryStream())
            {
                s.CopyTo(m);
                html = m.ToArray();
            }
            bool same = File.Exists(page) && File.ReadAllBytes(page).Length == html.Length
                        && Convert.ToBase64String(File.ReadAllBytes(page)) == Convert.ToBase64String(html);
            if (!same) File.WriteAllBytes(page, html);

            string url = "file:///" + page.Replace('\\', '/');
            string[] edges = {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe")
            };
            foreach (string e in edges)
            {
                if (File.Exists(e))
                {
                    Process.Start(e, "--app=\"" + url + "\" --window-size=760,900");
                    return;
                }
            }
            Process.Start(page);
        }
        catch (Exception ex)
        {
            MessageBox.Show("할 일 목록을 여는 중에 문제가 생겼습니다.\n\n" + ex.Message, "교사용 할 일 목록");
        }
    }
}
