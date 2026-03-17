using System.Collections.Generic;
using Mvc.Mailer;
using mrsiteprice.Website.Model;

namespace mrsiteprice.Website.Mailers
{
    public interface IContactMailer
    {
        MvcMailMessage Contact(List<string> emails, Contact _Contact);
    }
}