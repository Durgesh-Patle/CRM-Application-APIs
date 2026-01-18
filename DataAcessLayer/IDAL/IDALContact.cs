using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static CylsysCrmApi.Models.ContactModel;

namespace CylsysCrmApi.IDAL
{
    public interface IDALContact
    {
        List<ContactList> GetContactList(int? start, int? length, string searchText, string sortColumn, string sortDirection, int companyId);
    }
}