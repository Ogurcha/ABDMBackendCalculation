using Abdm.Calculation.BLL.Enums;

namespace Abdm.Calculation.BLL.Models
{
    /// <summary>
    /// Свойства материала поверхности
    /// </summary>
    public class MaterialRaw
    {
        /// <summary>
        /// Материал поверхности
        /// </summary>
        public MaterialTypeEnum? MaterialType { get; set; }

        /// <summary>
        /// Тип статической системы
        /// </summary>
        public StaticSystemTypeEnum? StaticSystemType { get; set; }

        /// <summary>
        /// Тип пролётного строения
        /// </summary>
        public SuperStructureTypeEnum? SuperStructureType { get; set; }

        /// <summary>
        /// Материал поверхности, если это опора
        /// </summary>
        public MaterialTypeEnum? PillarMaterialType { get; set; }

        /// <summary>
        /// Тип опоры
        /// </summary>
        public PillarTypeEnum? PillarType { get; set; }
    }
}
