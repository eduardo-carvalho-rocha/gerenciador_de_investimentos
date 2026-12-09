using Microsoft.EntityFrameworkCore;
using GerenciadorDeInvestimentos.DBContext;

namespace GerenciadorDeInvestimentos;

internal static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        SQLitePCL.Batteries.Init();


        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Cria o banco e aplica as migrations pendentes antes de abrir o formulário.
        // Usa a versão síncrona (Migrate) e não MigrateAsync: o Main é STA (exigido pelo WinForms) e não pode
        // ser async, e sem aguardar a conclusão o formulário poderia consultar tabelas que ainda não existem.
        using (var db = new GerenciadorDeInvestimentos_DBContext())
        {
            db.Database.Migrate();
        }

        Application.Run(new Frm_Principal());
    }
}