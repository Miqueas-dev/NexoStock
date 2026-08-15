using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexoStock.Migrations
{
    public partial class AgregarMensajesChat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MensajesChat",
                columns: table => new
                {
                    IdMensajeChat = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation(
                            "SqlServer:Identity",
                            "1, 1"),

                    Remitente = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: false),

                    Destinatario = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: true),

                    RolRemitente = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false),

                    Contenido = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: false),

                    FechaEnvio = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    EsGlobal = table.Column<bool>(
                        type: "bit",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_MensajesChat",
                        x => x.IdMensajeChat);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MensajesChat_Destinatario",
                table: "MensajesChat",
                column: "Destinatario");

            migrationBuilder.CreateIndex(
                name: "IX_MensajesChat_FechaEnvio",
                table: "MensajesChat",
                column: "FechaEnvio");

            migrationBuilder.CreateIndex(
                name: "IX_MensajesChat_Remitente",
                table: "MensajesChat",
                column: "Remitente");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MensajesChat");
        }
    }
}