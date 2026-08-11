Aqui está o seu conteúdo organizado em um formato **Markdown** estruturado, limpo e escaneável:

---

# Caderno de Exercícios e Especificações de Sistemas

---

## 1. Exercício de Lógica: Dicionário de Notas

### 📌 Objetivo

Criar uma estrutura de dados do tipo Dicionário para armazenar as notas dos alunos e gerar um relatório consolidado da turma.

### ⚙️ Estrutura de Dados

* **Chave (`String`):** Nome do aluno
* **Valor (`Double`):** Nota do aluno

### 📊 Requisitos e Cálculos

1. **Entrada de Dados:** Preencher o dicionário armazenando os nomes e as notas digitadas.
2. **Processamento:**
* **Média da turma:** Cálculo da média aritmética de todas as notas.
* **Maior nota:** Identificação da maior nota registrada.
* **Menor nota:** Identificação da menor nota registrada.
* **Alunos Aprovados:** Quantidade de alunos com $\text{nota} > 7$.
* **Alunos Reprovados:** Quantidade de alunos com $\text{nota} < 7$.
* **Alunos em Recuperação:** Quantidade de alunos com $\text{nota} \in \{4, 5, 6\}$.


3. **Saída:** Retornar um relatório final com todas as estatísticas acima.

---

## 2. Modelagem de Domínio: Sistema Veterinário

Mapeamento das entidades e seus respectivos atributos para o sistema de gestão veterinária:

### 🐶 Animais

* `id_animal`
* `espécie`
* `raça`
* `nome`
* `cor`
* `tamanho`
* `sexo`
* `peso`
* `idade`
* `status`

### 🩺 Atendimentos

* `id_atendimento`
* `duração`
* `data`
* `hora`
* `id_animal`
* `id_veterinario`
* `sintomas`
* `diagnostico`
* `observacoes`
* `status_atendimento`
* `peso_atual`

### 👨‍⚕️ Veterinários

* `nome`
* `especialidade`
* `CRMV`
* `telefone`
* `email`
* `horario`

### 🏥 Clínicas

* `id`
* `nome`
* `CNPJ`
* `endereço`
* `telefone`
* `email`
* `horario_funcionamento`
* `lista_funcionarios`
* `lista_atendimentos`

### 📋 Procedimentos

* `id`
* `nome`
* `descrição`
* `valor`
* `duração`
* `id_veterinario`
* `id_animal`
* `id_atendimento`

### 👤 Tutor

* `id`
* `nome`
* `CPF`
* `email`
* `telefone`
* `id_animal`

---

## 3. Atividade Prática: Catálogo de Imóveis Web

> **Modalidade:** Atividade Individual

### 🏠 Contexto

Uma imobiliária precisa organizar o seu catálogo de imóveis categorizando-os entre **Casas** e **Apartamentos**, bem como por modalidade de negócio (**Venda** ou **Aluguel**).

### 🛠️ Etapas do Desenvolvimento

1. **Biblioteca de Classes (Class Library):**
* Defina as classes e entidades separadamente em um projeto do tipo Biblioteca de Classes.


2. **Integração:**
* Importe a biblioteca de classes gerada para dentro do seu projeto Web principal.


3. **Controller Principal:**
* Crie e preencha uma lista do tipo `List<Imovel>` contendo **5 imóveis** de diferentes categorias e tipos.


4. **View:**
* Passe a lista para a View e imprima os dados dos 5 imóveis de forma organizada na interface.