# View SQLite DB Content

During the development of a SQLite database, you can use the following tools to view its content:

## VS Code extensions

[SQLite](https://marketplace.visualstudio.com/items?itemName=alexcvzz.vscode-sqlite)

![SQLite](./attachments/how-to-view-sqlite-db/sqlite.png)

[SqLiteViewer](https://marketplace.visualstudio.com/items?itemName=qwtel.sqlite-viewer)

![sqliteViewer](./attachments/how-to-view-sqlite-db/sqliteviewer.png)

## Visual Studio extensions

[SQLite and SQL Server Compact Toolbox](https://marketplace.visualstudio.com/items?itemName=ErikEJ.SQLServerCompactSQLiteToolbox)

![sqliteSqlservertoolbox](./attachments/how-to-view-sqlite-db/sqlitesqlservertoolbox.png)

[EF Core Power Tools](https://marketplace.visualstudio.com/items?itemName=ErikEJ.EFCorePowerTools)

Need to right click the project that instantiates the DbContext class. And that project must have a dependency to Microsoft.EntityFrameworkCore.Design. In our case it is only Activities.Plugin

![EfCorePowerTools](./attachments/how-to-view-sqlite-db/efcorepowertools.png)

## Standalone App

[DB Browser for SQLite](https://sqlitebrowser.org/)

![DBBrowserSqlite](./attachments/how-to-view-sqlite-db/dbbrowsersqlite.png)
