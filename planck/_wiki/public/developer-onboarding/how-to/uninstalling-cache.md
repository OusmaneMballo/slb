# How to migrate to IRIS database

This article is kept as archive. This case should not be needed on new environments

* Stop the services and remove all caché database with the command:
    ```powershell
    planck-cli clean
    ```

* Uninstall caché:
    ```powershell
    choco uninstall planck-core-cachedat -y
    choco uninstall planck-core-database -y
    ```

* Delete c:\InterSystems folder. If you can't, restart your environment
* Install IRIS
    ```powershell
    planck-cli install-iris
    ```
