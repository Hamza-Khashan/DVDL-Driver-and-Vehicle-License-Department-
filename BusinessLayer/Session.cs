namespace BusinessLayer
{
    // The user who is currently logged in. Set by the login form,
    // read wherever a "CreatedByUserID" is needed.
    public static class Session
    {
        public static UserServices CurrentUser { get; set; }
    }
}
