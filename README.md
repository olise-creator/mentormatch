# MentorMatch

## Base de données

La base de données SQLite est créée dans la console du Gestionnaire de package, avec **MentorMatch.Data** comme projet par défaut :

```
Add-Migration MigrationInitiale
Update-Database
```

Emplacement du fichier : `C:\Users\<nom>\MentorMatch\mentormatch.db` (le même fichier est utilisé par la console et par l'application).

L'application n'applique pas les migrations au démarrage : elle ajoute seulement les données initiales (`DataSeeder`).
