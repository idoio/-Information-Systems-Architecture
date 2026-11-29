using AnimeFigures.Model;
using AnimeFigures.Shared;

namespace AnimeFigures.ViewModel
{
    /// <summary>
    /// Маппер между доменной сущностью Figure и объектом передачи данных FigureDto.
    /// Обеспечивает синхронизацию данных между ViewModel и бизнес-логикой,
    /// не позволяя доменным объектам проникать в представление.
    /// </summary>
    internal static class FigureMapper
    {
        /// <summary>
        /// Преобразует доменную фигурку в DTO для отображения в представлении
        /// </summary>
        /// <param name="figure">Доменная сущность, полученная из бизнес-логики</param>
        /// <returns>DTO с копиями значений свойств</returns>
        public static FigureDto ToDto(Figure figure)
        {
            return new FigureDto
            {
                Id = figure.Id,
                Name = figure.Name,
                Character = figure.Character,
                Anime = figure.Anime,
                Manufacturer = figure.Manufacturer,
                Price = figure.Price,
                Scale = figure.Scale,
                Height = figure.Height,
                ReleaseDate = figure.ReleaseDate,
                InStock = figure.InStock
            };
        }

        /// <summary>
        /// Копирует значения свойств из одного DTO в другой.
        /// Используется для заполнения буфера редактирования по выбранной фигурке
        /// и для очистки полей ввода.
        /// </summary>
        /// <param name="source">Источник значений</param>
        /// <param name="target">Приёмник значений</param>
        public static void CopyTo(FigureDto source, FigureDto target)
        {
            target.Id = source.Id;
            target.Name = source.Name;
            target.Character = source.Character;
            target.Anime = source.Anime;
            target.Manufacturer = source.Manufacturer;
            target.Price = source.Price;
            target.Scale = source.Scale;
            target.Height = source.Height;
            target.ReleaseDate = source.ReleaseDate;
            target.InStock = source.InStock;
        }

        /// <summary>
        /// Создаёт пустой DTO для формы добавления новой фигурки
        /// </summary>
        /// <returns>DTO со значениями по умолчанию</returns>
        public static FigureDto CreateEmpty()
        {
            return new FigureDto
            {
                ReleaseDate = DateTime.Today
            };
        }
    }
}