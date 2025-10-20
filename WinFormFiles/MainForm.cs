namespace WinFormFiles
{
    public partial class MainForm : Form
    {
        // Шлях до зображення є відносний
        // Шлях до хображення, якщо воно відсутнє
        private string noImage = @"images\bober.jpg";
        public MainForm()
        {
            InitializeComponent();

            if (File.Exists(noImage))
            {
                pbImage.Image = Image.FromFile(noImage);
                // MessageBox.Show("Файл зображення для відсутніх зображень знайдено.");
            }
            else
            {
                MessageBox.Show("Файл зображення для відсутніх зображень не знайдено.");
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            // Створюємо діалогове вікно для вибору файлу
            OpenFileDialog dlgOpenFile = new OpenFileDialog();
            // Налаштовуємо фільтр, хоча й будемо перевіряти вручну
            dlgOpenFile.Filter = "Image Files(*.JPG;*.JPEG;*.PNG)|*.JPG;*.JPEG;*.PNG|All files (*.*)|*.*";

            // Показуємо вікно і, якщо користувач натиснув "OK", продовжуємо
            if (dlgOpenFile.ShowDialog() == DialogResult.OK)
            {
                string filePath = dlgOpenFile.FileName;

                // 1. ПЕРЕВІРКА ТИПУ ФАЙЛУ РОЗШИРЕННЯ
                // Отримуємо розширення файлу і переводимо його в нижній регістр для зручності порівняння
                string fileExtension = Path.GetExtension(filePath).ToLower();

                if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                {
                    MessageBox.Show("Помилка! Будь ласка, оберіть файл зображення формату JPG, JPEG або PNG.");
                    return; // Виходимо
                }

                // ПЕРЕВІРКА РОЗМІРУ ФАЙЛУ
                FileInfo fileInfo = new FileInfo(filePath);
                // 5 МБ в байтах = 5 * 1024 * 1024 = 5242880
                if (fileInfo.Length > 5242880)
                {
                    MessageBox.Show("Помилка! Файл занадто великий (більше 5 МБ).");
                    return; // Виходимо
                }

                // Якщо всі перевірки пройдено, показуємо шлях і саме зображення
                txtSelectFile.Text = filePath;
                pbImage.Image = Image.FromFile(filePath);
            }
        }


        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void txtSelectFile_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
