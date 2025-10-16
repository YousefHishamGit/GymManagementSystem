using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface ISessionService
    {
        IEnumerable<SessionViewModel> GettAllSessions();
        SessionViewModel? GetSessionById(int sessionId);
        bool CreateSession(CreateSessionViewModel createSessionViewModel);
        UpdatedSessionViwMode? GetSessionForUpdate(int sessionId);
        bool UpdateSession(int sessionId, UpdatedSessionViwMode updatedSessionViwMode);
        bool DeleteSession(int sessionId);
    }
}
