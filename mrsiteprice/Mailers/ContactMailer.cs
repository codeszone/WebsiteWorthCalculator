using System.Collections.Generic;
using Mvc.Mailer;
using mrsiteprice.Website.Model;

namespace mrsiteprice.Website.Mailers
{ 
    public class ContactMailer : MailerBase, IContactMailer 	
	{
		public ContactMailer()
		{
			MasterName="_Layout";
		}

        public virtual MvcMailMessage Contact(List<string> emails, Contact _Contact)
		{
			//ViewBag.Data = someObject;
			return Populate(x =>
			{
				x.Subject = "Welcome";
				x.ViewName = "Welcome";
				x.To.Add("some-email@example.com");
			});
		}
 	}
}