namespace AnimeFigures.WpfView
{
    /// <summary>
    /// Главное представление приложения.
    /// Вся логика вынесена в MainViewModel, взаимодействие с ней выполняется
    /// через привязки XAML, поэтому code-behind содержит только инициализацию разметки.
    /// </summary>
    public partial class MainView : ViewBase
    {
        /// <summary>
        /// Конструктор представления
        /// </summary>
        public MainView()
        {
            InitializeComponent();
        }
    }
}