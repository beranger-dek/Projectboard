using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;
using DomainBoard = Projectboard.Domain.Entities.Board;
using Priority = Projectboard.Domain.Entities.Priority;

namespace Projectboard.Application.Features.Board.Commands.SeedDemoBoard
{
    public class SeedDemoBoardHandler : ICommandHandler<SeedDemoBoardCommand, Guid>
    {
        private readonly IBoardRepository _boardRepository;

        public SeedDemoBoardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<Guid> Handle(SeedDemoBoardCommand command)
        {
            var board = DomainBoard.Create("Refonte du site web", command.RequestingUserId, "À faire", "En cours", "Terminé");

            var backlog = board.AddColumn("À faire plus tard");
            var todo = board.Columns.First(c => c.Title == "À faire");
            var inProgress = board.Columns.First(c => c.Title == "En cours");
            var done = board.Columns.First(c => c.Title == "Terminé");
            var c1 = backlog.AddCard("Rédiger le brief du projet");
            c1.SetPriority(Priority.Low);

            var c2 = backlog.AddCard("Mettre en place les statistiques");
            c2.SetPriority(Priority.Medium);

            var c3 = todo.AddCard("Créer la maquette de la page d'accueil");
            c3.SetPriority(Priority.High);
            c3.SetDueDate(DateTime.UtcNow.AddDays(3));
            c3.SetColor("navy");
            c3.AddComment(command.RequestingUserId, command.RequestingUserName, "On s'aligne sur la direction avant de commencer.");

            var c4 = todo.AddCard("Audit du contenu du site actuel");
            c4.SetPriority(Priority.Medium);
            c4.SetDueDate(DateTime.UtcNow.AddDays(-2));
            c4.SetColor("red");

            var c5 = todo.AddCard("Analyse de la concurrence");
            c5.SetPriority(Priority.Low);

            var c6 = inProgress.AddCard("Créer le menu de navigation responsive");
            c6.SetPriority(Priority.High);
            c6.SetDueDate(DateTime.UtcNow.AddDays(2));
            c6.SetColor("blue");
            c6.AssignUser(command.RequestingUserId);
            c6.AddComment(command.RequestingUserId, command.RequestingUserName, "Presque fini, il reste à peaufiner le menu mobile.");

            var c7 = inProgress.AddCard("Rédiger les textes de la landing page");
            c7.SetPriority(Priority.Medium);
            c7.AssignUser(command.RequestingUserId);

            var c8 = done.AddCard("Notes de la réunion de lancement");
            c8.SetPriority(Priority.Medium);

            var c9 = done.AddCard("Choisir la palette de couleurs");
            c9.SetPriority(Priority.Low);
            c9.SetColor("green");

            board.LogActivity("a créé ce tableau", command.RequestingUserId, command.RequestingUserName);

            _boardRepository.Add(board);
            _boardRepository.SaveChanges();

            return Result<Guid>.Success(board.Id);
        }
    }
}