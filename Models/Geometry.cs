using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Billet
{
    public class Geometry
    {
        public string ClosureType { get; set; } = "horizontal"; // тип затвора
        public double a { get; set; } = 150; // расстояние от края корпуса до оси открывания крышки
        public double alfa_cut { get; set; } = 0; // угол уклона резки зуба корпуса
        public double b_k { get; set; } = 5; // зазор просвета между внешним радиусом крышки и внутренним радиусом зева корпуса
        public double b_pr { get; set; } = 0; // зазор просвета между вырезом в крышке и внутренним радиусом зуба корпуса
        public double b_z { get; set; } = 20; // минимальный зазор между зубьями корпуса и крышки в открытом положении
        public double D_corp_ex { get; set; } = 0; // внешний диаметр корпуса
        public double D_nom { get; set; } = 1400; // проходное сечение корпуса
        public double D_pr { get; set; } = 1444; // внешний диаметр прокладки
        public double d { get; set; } = 0; // диаметр отверстия в крышке (для штуцера)
        public double f_1 { get; set; } = 10; // ширина фаски на обнижении зуба крышки
        public double f_2 { get; set; } = 3; // глубина фаски на обнижении зуба крышки
        public double f_3 { get; set; } = 15; // ширина фаски зуба крышки (если зуб цепляет при открытии)
        public double f_4 { get; set; } = 60; // высота фаски зуба крышки (если зуб цепляет при открытии)
        public double f_5 { get; set; } = 0; // ширина фаски зуба корпуса (если зуб цепляет при открытии)
        public double f_6 { get; set; } = 0; // высота фаски зуба корпуса (если зуб цепляет при открытии)
        public double f_7 { get; set; } = 2; // фаска по кругу на цилиндрической части крышки
        public double g { get; set; } = 40; // толщина хвостовика под приварку
        public double h { get; set; } = 0; // глубина уклона зуба корпуса
        public double h_ob { get; set; } = 2; // глубина обнижения крышки в зоне наплавки
        public double k_pr { get; set; } = 5; // отношение полного угла зуба к углу обнижения
        public double n { get; set; } = 16; // количество зубьев
        public double p { get; set; } = 10; // нахлест крышки на прокладку
        public double R_ex { get; set; } = 0; // внешний радиус крышки
        public double r_1 { get; set; } = 7; // радиус галтели по верхней плоскости в месте присоединения зуба к крышке
        public double r_2 { get; set; } = 2; // радиус скругления зуба корпуса по плоскости контакта
        public double r_3 { get; set; } = 10; // радиус резки
        public double r_4 { get; set; } = 7; // радиус скругления на обнижении зуба
        public double r_5 { get; set; } = 7.5; // радиус канавки под зубом корпуса
        public double r_6 { get; set; } = 7; // радиус скругления в сечении 5-5
        public double s_1 { get; set; } = 0; // толщина крышки
        public double s_11 { get; set; } = 20; // толщина зуба крышки
        public double s_21 { get; set; } = 10; // толщина зуба корпуса
        public double z { get; set; } = 10; // глубина обнижения зуба крышки

        /// <summary>
        /// Создает полную копию текущего объекта геометрии.
        /// </summary>
        public Geometry Clone()
        {
            return (Geometry)this.MemberwiseClone();
        }

        /// <summary>
        /// Восстанавливает параметры, которые изменяются в ходе подбора (кроме b_pr).
        /// </summary>
        public void RestoreFrom(Geometry source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            this.alfa_cut = source.alfa_cut;
            this.D_corp_ex = source.D_corp_ex;
            this.h = source.h;
            this.R_ex = source.R_ex;
            this.s_1 = source.s_1;
            this.s_11 = source.s_11;
            this.s_21 = source.s_21;
        }
    }
}
