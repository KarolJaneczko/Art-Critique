# Art-Critique

**Art-Critique** is an Android mobile application designed to enhance the appreciation and understanding of visual art of paintings and sculptures, with main theme of artwork exploration, critique, and education.
This project was created as part of a bachelor's thesis, made by Karol Janeczko.

## Technology Stack

### Mobile Application
- Framework: .NET MAUI (.NET 7.0)
- Platform Support: Android

### API
- Framework: ASP.NET Core Web API
- Database: MySQL, managed via Entity Framework Core for ORM
- Design Pattern: RESTful API architecture
- Authentication: Token-based authentication for user sessions

## Configuration

The API does not keep any credentials in the repository. Before running it, provide them with
[user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (from the `Art-Critique-Api` directory):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;user=<user>;password=<password>;database=art-critique-db"
dotnet user-secrets set "Encryption:Key" "<32-character key>"
dotnet user-secrets set "Mail:Address" "<mailbox address>"
dotnet user-secrets set "Mail:Password" "<mailbox password>"
```

or with the environment variables `ConnectionStrings__DefaultConnection`, `Encryption__Key`, `Mail__Address` and `Mail__Password`.
Mail settings are optional; without them registration e-mails are not sent.

The user rows in `Database/art-critique-db_t_user.sql` have their passwords removed, so set new passwords for them
(encrypted with your own `Encryption:Key`) or register new accounts.

## Assets

### Fonts
- [Pragmatica Extra Light](https://www.cufonfonts.com/font/pragmatica-extralight)
- [Pragmatica Medium](https://www.fontsmarket.com/font-download/pragmatica-medium)

### Icons
All free icons used in the project came from [Flaticon](https://www.flaticon.com/)

**Disclaimer** - This application is a student project intended for only educational purposes.
