using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MigracionTareas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tarea_TareaId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tarea_TareaSucesoraId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_RecursoTarea_Tarea_TareaId",
                table: "RecursoTarea");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tarea_TareaId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tarea_TareaPredecesoraId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Tarea_Proyectos_ProyectoId",
                table: "Tarea");

            migrationBuilder.DropForeignKey(
                name: "FK_TareaUsuario_Tarea_TareasAsignadasId",
                table: "TareaUsuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tarea",
                table: "Tarea");

            migrationBuilder.RenameTable(
                name: "Tarea",
                newName: "Tareas");

            migrationBuilder.RenameIndex(
                name: "IX_Tarea_ProyectoId",
                table: "Tareas",
                newName: "IX_Tareas_ProyectoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tareas",
                table: "Tareas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencia_Tareas_TareaId",
                table: "Dependencia",
                column: "TareaId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_Sucesor_Tareas_TareaId",
                table: "Sucesor",
                column: "TareaId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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

            migrationBuilder.AddForeignKey(
                name: "FK_TareaUsuario_Tareas_TareasAsignadasId",
                table: "TareaUsuario",
                column: "TareasAsignadasId",
                principalTable: "Tareas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tareas_TareaId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencia_Tareas_TareaSucesoraId",
                table: "Dependencia");

            migrationBuilder.DropForeignKey(
                name: "FK_RecursoTarea_Tareas_TareaId",
                table: "RecursoTarea");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tareas_TareaId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Sucesor_Tareas_TareaPredecesoraId",
                table: "Sucesor");

            migrationBuilder.DropForeignKey(
                name: "FK_Tareas_Proyectos_ProyectoId",
                table: "Tareas");

            migrationBuilder.DropForeignKey(
                name: "FK_TareaUsuario_Tareas_TareasAsignadasId",
                table: "TareaUsuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tareas",
                table: "Tareas");

            migrationBuilder.RenameTable(
                name: "Tareas",
                newName: "Tarea");

            migrationBuilder.RenameIndex(
                name: "IX_Tareas_ProyectoId",
                table: "Tarea",
                newName: "IX_Tarea_ProyectoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tarea",
                table: "Tarea",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencia_Tarea_TareaId",
                table: "Dependencia",
                column: "TareaId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencia_Tarea_TareaSucesoraId",
                table: "Dependencia",
                column: "TareaSucesoraId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecursoTarea_Tarea_TareaId",
                table: "RecursoTarea",
                column: "TareaId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sucesor_Tarea_TareaId",
                table: "Sucesor",
                column: "TareaId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sucesor_Tarea_TareaPredecesoraId",
                table: "Sucesor",
                column: "TareaPredecesoraId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tarea_Proyectos_ProyectoId",
                table: "Tarea",
                column: "ProyectoId",
                principalTable: "Proyectos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TareaUsuario_Tarea_TareasAsignadasId",
                table: "TareaUsuario",
                column: "TareasAsignadasId",
                principalTable: "Tarea",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
