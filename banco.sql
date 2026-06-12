DROP TABLE IF EXISTS StatusSistema;

CREATE TABLE StatusSistema (
    id INTEGER PRIMARY KEY AUTOINCREMENT, 
    dataHora TEXT NOT NULL,              
    sistemaOperacional TEXT NOT NULL     
);