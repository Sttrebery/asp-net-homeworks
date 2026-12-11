using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace homework_12.Migrations;

/// <inheritdoc />
public partial class _20261211113731_AddArticleCreatedAtDefault : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Articles",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                Author = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Articles", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Articles",
            columns: new[] { "Id", "Author", "Content", "Title", "UpdatedAt" },
            values: new object[,]
            {
                { 1, "Андрей Андреев", "Работа с SDR часто кажется чем-то из разряда чёрной магии, доступной только радиоинженерам. Но на деле порог входа здесь гораздо ниже, чем принято думать. Чтобы в этом убедиться, мы создадим рабочий FM-радиоприёмник — без паяльника, исключительно программно. Момент, когда из потока сырых чисел в коде впервые начинает играть музыка, даёт мощнейший заряд мотивации для изучения SDR и DSP.", "Свой FM-приёмник без паяльника: первый шаг в мир SDR", null },
                { 2, "Дмитрий Логинов", "Специально для этого цикла я сделал макет конвейера с роботом-манипулятором. Сам конвейер собран из LEGO, а рукой-манипулятором у нас выступает SO-101. На нём мы и проведём наши эксперименты: освоим работу по координатам, подключим к делу OpenCV, обучим модель-навык ACT, а в будущем ещё поработаем с VLA. По ходу этих экспериментов вы сами будете видеть, с какими проблемами сталкиваются промроботы и как эти проблемы решить проще всего. В выводах я буду подводить итоги, но, думаю, вы и сами к ним придёте при прочтении.", "Почему ИИ до сих пор не в каждом промышленном роботе? Проводим эксперимент", null },
                { 3, "Олег Гусев", "На обычных электростанциях, имеющих надежную связь с единой энергосистемой, все генераторы работают с единой частотой. Эту частоту можно даже посмотреть в режиме «почти онлайн» на сайте системного оператора. Частота определяется скоростью, с которой вращаются роторы генераторов, подключенных к энергосистеме, и это показатель её «здоровья». Важен баланс всей генерируемой и потребляемой мощности. Турбины, которые вращают генераторы, стараются увеличить скорость вращения ротора, создавая механический момент, а генераторы вырабатывают электроэнергию, создавая электромагнитный момент, тормозящий ротор. Поддержать стабильную скорость вращения можно, только если эти моменты равны. Как только где-то включается какая-то нагрузка, все генераторы в единой энергосистеме начинают немного сильнее тормозить свои роторы, и скорость их вращения (читай: частота энергосистемы) начинает падать. Если всё пройдет штатно, падение скорости вращения «заметят» регуляторы турбин, чуть-чуть увеличат объем подаваемого в турбину пара, воды или газа, тем самым увеличив механический момент, и восстановят паритет, возвращая скорость вращения и частоту к номинальным параметрам.\n\nЧто будет, если мощности турбин не хватит?", "Динамическая устойчивость генераторов в картинках", null }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Articles");
    }
}
