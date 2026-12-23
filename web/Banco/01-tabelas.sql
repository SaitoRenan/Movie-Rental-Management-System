-- Tabelas do sistema. Rodam sozinhas quando o programa liga; se já existem, nada muda.
-- COLLATE utf8mb4_unicode_ci: na busca, "joao" acha "João".

-- copias é quantas fitas a loja tem. Quantas sobram na prateleira é uma conta: copias - locações em aberto.
CREATE TABLE IF NOT EXISTS filmes (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    titulo        VARCHAR(80) NOT NULL,
    genero        ENUM ('Ação', 'Animação', 'Comédia', 'Drama', 'Ficção', 'Romance', 'Terror') NOT NULL,
    ano           INT         NOT NULL,
    diretor       VARCHAR(80) NOT NULL,
    duracao_min   INT         NOT NULL,
    classificacao INT         NOT NULL, -- idade mínima; 0 é livre
    copias        INT         NOT NULL,
    UNIQUE (titulo, ano)
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS clientes (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    nome       VARCHAR(80)  NOT NULL,
    cpf        CHAR(11)     NOT NULL UNIQUE,
    nascimento DATE         NOT NULL,
    telefone   VARCHAR(20)  NOT NULL,
    endereco   VARCHAR(160) NOT NULL
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS atendentes (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    nome     VARCHAR(80)    NOT NULL,
    cpf      CHAR(11)       NOT NULL UNIQUE,
    telefone VARCHAR(20)    NOT NULL,
    salario  DECIMAL(10, 2) NOT NULL
) COLLATE utf8mb4_unicode_ci;

-- devolvida_em vazio (NULL) quer dizer que o filme ainda está com o cliente.
CREATE TABLE IF NOT EXISTS locacoes (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    filme_id     INT           NOT NULL,
    cliente_id   INT           NOT NULL,
    atendente_id INT           NOT NULL,
    alugada_em   DATE          NOT NULL,
    prevista     DATE          NOT NULL,
    devolvida_em DATE          NULL,
    valor        DECIMAL(8, 2) NOT NULL,
    multa        DECIMAL(8, 2) NOT NULL DEFAULT 0,
    CONSTRAINT fk_locacao_filme FOREIGN KEY (filme_id) REFERENCES filmes (id),
    CONSTRAINT fk_locacao_cliente FOREIGN KEY (cliente_id) REFERENCES clientes (id),
    CONSTRAINT fk_locacao_atendente FOREIGN KEY (atendente_id) REFERENCES atendentes (id)
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS usuarios (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    usuario    VARCHAR(40)  NOT NULL UNIQUE,
    senha_hash VARCHAR(200) NOT NULL
) COLLATE utf8mb4_unicode_ci;
