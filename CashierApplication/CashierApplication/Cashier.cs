using System;

namespace UserAccountNamespace
{
	public class Cashier : UserAccount
	{
		private string department;

		public Cashier(string name, string dept, string uName, string password)
			: base(name, uName, password)
		{
			department = dept;
		}

		public override bool validateLogin(string uName, string password)
		{
			return (uName == user_name && password == user_password);
		}

		public string getDepartment()
		{
			return department;
		}
	}
}