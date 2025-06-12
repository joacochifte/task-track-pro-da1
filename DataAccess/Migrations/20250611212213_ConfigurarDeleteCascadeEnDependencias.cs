using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ConfigurarDeleteCascadeEnDependencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tareas_TareaSucesoraId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_RecursoTarea_Tareas_TareaId",
                table: "RecursoTarea");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tareas_TareaPredecesoraId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Tareas_Proyectos_ProyectoId",
                table: "Tareas");

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencia_Tareas_TareaSucesoraId",
                table: "Dependencia",
                column: "TareaSucesoraId",
                principalTable: "Tareas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecursoTarea_Tareas_TareaId",
                table: "RecursoTarea",
                column: "TareaId",
                principalTable: "Tareas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sucesor_Tareas_TareaPredecesoraId",
                table: "Sucesor",
                column: "TareaPredecesoraId",
                principalTable: "Tareas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tareas_Proyectos_ProyectoId",
                table: "Tareas",
                column: "ProyectoId",
                principalTable: "Proyectos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tareas_TareaSucesoraId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_RecursoTarea_Tareas_TareaId",
                table: "RecursoTarea");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tareas_TareaPredecesoraId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Tareas_Proyectos_ProyectoId",
                table: "Tareas");

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencia_Tareas_TareaSucesoraId",
                table: "Dependencia",
                column: "TareaSucesoraId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecursoTarea_Tareas_TareaId",
                table: "RecursoTarea",
                column: "TareaId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sucesor_Tareas_TareaPredecesoraId",
                table: "Sucesor",
                column: "TareaPredecesoraId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tareas_Proyectos_ProyectoId",
                table: "Tareas",
                column: "ProyectoId",
                principalTable: "Proyectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
