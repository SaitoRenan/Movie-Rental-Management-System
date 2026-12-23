-- Dados de exemplo. Só entram se o banco estiver vazio. As pessoas e os CPFs são inventados.

INSERT INTO filmes (id, titulo, genero, ano, diretor, duracao_min, classificacao, copias) VALUES
    (1, 'Mad Max: Estrada da Fúria', 'Ação', 2015, 'George Miller', 120, 16, 3),
    (2, 'Matrix', 'Ação', 1999, 'Lana e Lilly Wachowski', 136, 14, 4),
    (3, 'O Tigre e o Dragão', 'Ação', 2000, 'Ang Lee', 120, 14, 1),
    (4, 'Tropa de Elite', 'Ação', 2007, 'José Padilha', 115, 16, 2),
    (5, 'A Viagem de Chihiro', 'Animação', 2001, 'Hayao Miyazaki', 125, 0, 2),
    (6, 'O Menino e o Mundo', 'Animação', 2013, 'Alê Abreu', 80, 0, 2),
    (7, 'Toy Story', 'Animação', 1995, 'John Lasseter', 81, 0, 3),
    (8, 'O Auto da Compadecida', 'Comédia', 2000, 'Guel Arraes', 104, 12, 3),
    (9, 'Curtindo a Vida Adoidado', 'Comédia', 1986, 'John Hughes', 103, 12, 2),
    (10, 'Saneamento Básico', 'Comédia', 2007, 'Jorge Furtado', 112, 12, 1),
    (11, 'Central do Brasil', 'Drama', 1998, 'Walter Salles', 113, 12, 2),
    (12, 'Cidade de Deus', 'Drama', 2002, 'Fernando Meirelles', 130, 16, 3),
    (13, 'Whiplash', 'Drama', 2014, 'Damien Chazelle', 107, 12, 1),
    (14, 'Bacurau', 'Drama', 2019, 'Juliano Dornelles e Kleber Mendonça Filho', 131, 16, 2),
    (15, 'De Volta para o Futuro', 'Ficção', 1985, 'Robert Zemeckis', 116, 0, 3),
    (16, 'Interestelar', 'Ficção', 2014, 'Christopher Nolan', 169, 10, 2),
    (17, 'Blade Runner', 'Ficção', 1982, 'Ridley Scott', 117, 14, 1),
    (18, 'Lisbela e o Prisioneiro', 'Romance', 2003, 'Guel Arraes', 106, 12, 2),
    (19, 'Antes do Amanhecer', 'Romance', 1995, 'Richard Linklater', 101, 12, 1),
    (20, 'O Iluminado', 'Terror', 1980, 'Stanley Kubrick', 146, 16, 2),
    (21, 'Corra!', 'Terror', 2017, 'Jordan Peele', 104, 14, 1),
    (22, 'Alien', 'Terror', 1979, 'Ridley Scott', 117, 14, 1);

INSERT INTO clientes (id, nome, cpf, nascimento, telefone, endereco) VALUES
    (1, 'Marina Duarte', '00000002135', '1990-04-12', '(69) 90000-0011', 'Rua das Mangueiras, 120, Nova Brasília'),
    (2, 'Otávio Ramos', '00000002216', '1984-11-03', '(69) 90000-0012', 'Avenida Brasil, 845, Centro'),
    (3, 'Cíntia Bastos', '00000002305', '1997-07-25', '(69) 90000-0013', 'Rua dos Mineiros, 33, Urupá'),
    (4, 'Joel Nogueira', '00000002488', '1979-02-18', '(69) 90000-0014', 'Rua Seis de Maio, 410, Centro'),
    (5, 'Paula Teixeira', '00000002569', '2011-09-30', '(69) 90000-0015', 'Rua Goiânia, 78, Nova Brasília'),
    (6, 'Renato Sales', '00000002640', '1993-06-07', '(69) 90000-0016', 'Avenida Marechal Rondon, 1500, Centro');

INSERT INTO atendentes (id, nome, cpf, telefone, salario) VALUES
    (1, 'Sandra Vilela', '00000004189', '(69) 90000-0021', 2100.00),
    (2, 'Davi Moreira', '00000004260', '(69) 90000-0022', 1980.00);

-- As datas são contadas a partir de hoje, para sempre haver filme na rua e um atrasado.
INSERT INTO locacoes (filme_id, cliente_id, atendente_id, alugada_em, prevista, devolvida_em, valor, multa) VALUES
    (2, 1, 1, DATE_SUB(CURDATE(), INTERVAL 60 DAY), DATE_SUB(CURDATE(), INTERVAL 57 DAY), DATE_SUB(CURDATE(), INTERVAL 58 DAY), 25.00, 0.00),
    (12, 2, 1, DATE_SUB(CURDATE(), INTERVAL 55 DAY), DATE_SUB(CURDATE(), INTERVAL 52 DAY), DATE_SUB(CURDATE(), INTERVAL 51 DAY), 25.00, 5.00),
    (8, 3, 2, DATE_SUB(CURDATE(), INTERVAL 48 DAY), DATE_SUB(CURDATE(), INTERVAL 45 DAY), DATE_SUB(CURDATE(), INTERVAL 45 DAY), 25.00, 0.00),
    (7, 4, 2, DATE_SUB(CURDATE(), INTERVAL 40 DAY), DATE_SUB(CURDATE(), INTERVAL 37 DAY), DATE_SUB(CURDATE(), INTERVAL 38 DAY), 25.00, 0.00),
    (2, 6, 1, DATE_SUB(CURDATE(), INTERVAL 33 DAY), DATE_SUB(CURDATE(), INTERVAL 30 DAY), DATE_SUB(CURDATE(), INTERVAL 31 DAY), 25.00, 0.00),
    (16, 1, 2, DATE_SUB(CURDATE(), INTERVAL 28 DAY), DATE_SUB(CURDATE(), INTERVAL 25 DAY), DATE_SUB(CURDATE(), INTERVAL 25 DAY), 25.00, 0.00),
    (12, 4, 1, DATE_SUB(CURDATE(), INTERVAL 21 DAY), DATE_SUB(CURDATE(), INTERVAL 18 DAY), DATE_SUB(CURDATE(), INTERVAL 19 DAY), 25.00, 0.00),
    (8, 6, 2, DATE_SUB(CURDATE(), INTERVAL 14 DAY), DATE_SUB(CURDATE(), INTERVAL 11 DAY), DATE_SUB(CURDATE(), INTERVAL 11 DAY), 25.00, 0.00),
    (2, 3, 1, DATE_SUB(CURDATE(), INTERVAL 10 DAY), DATE_SUB(CURDATE(), INTERVAL 7 DAY), DATE_SUB(CURDATE(), INTERVAL 8 DAY), 25.00, 0.00),
    (15, 5, 2, DATE_SUB(CURDATE(), INTERVAL 9 DAY), DATE_SUB(CURDATE(), INTERVAL 6 DAY), DATE_SUB(CURDATE(), INTERVAL 7 DAY), 25.00, 0.00),
    (3, 2, 1, DATE_SUB(CURDATE(), INTERVAL 2 DAY), DATE_ADD(CURDATE(), INTERVAL 1 DAY), NULL, 25.00, 0),
    (21, 1, 2, DATE_SUB(CURDATE(), INTERVAL 1 DAY), DATE_ADD(CURDATE(), INTERVAL 2 DAY), NULL, 25.00, 0),
    (13, 4, 2, DATE_SUB(CURDATE(), INTERVAL 7 DAY), DATE_SUB(CURDATE(), INTERVAL 4 DAY), NULL, 25.00, 0),
    (2, 6, 1, DATE_SUB(CURDATE(), INTERVAL 0 DAY), DATE_ADD(CURDATE(), INTERVAL 3 DAY), NULL, 25.00, 0),
    (18, 3, 1, DATE_SUB(CURDATE(), INTERVAL 1 DAY), DATE_ADD(CURDATE(), INTERVAL 2 DAY), NULL, 25.00, 0);
