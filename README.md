# ✈️ Sistema de Radar de Controle de Tráfego Aéreo

## 📌 Sobre o Projeto

Este projeto consiste no desenvolvimento de um sistema de radar de controle de tráfego aéreo simplificado utilizando **C# Windows Forms**.

O objetivo é criar uma interface gráfica capaz de representar um radar, identificar aeronaves dentro da área de alcance e classificá-las visualmente através de cores.

---
## 👨‍💻 Autor

João Vinícius 

- Curso Técnico em Informática

## 🎯 Objetivos

- Criar uma tela gráfica de radar com tamanho de **800x600 pixels**.
- Desenhar um radar circular no centro da tela.
- Representar aeronaves como pequenos círculos.
- Verificar se cada aeronave está dentro ou fora do alcance do radar.
- Exibir aeronaves dentro do radar na cor verde.
- Exibir aeronaves fora do radar na cor vermelha.

---

## 🖥️ Funcionamento

O radar possui:

- **Centro:** C = (400, 300)
- **Raio:** R = 200 pixels

O círculo do radar é desenhado apenas com sua borda, sem preenchimento.

As aeronaves utilizadas no teste são:


P1 = (450,350)
P2 = (200,100)
P3 = (400,200)
P4 = (550,450)
P5 = (380,280)


---

## 🧮 Lógica de Detecção

Para verificar se uma aeronave está dentro da área do radar é calculada a distância entre o ponto da aeronave e o centro do radar.

Fórmula:


D = √((Xp - Xc)² + (Yp - Yc)²)


Para melhorar o desempenho, a comparação é feita utilizando apenas os quadrados:


(Xp - Xc)² + (Yp - Yc)² <= R²


### Resultado:

🟢 **Dentro do radar**
- A aeronave é desenhada na cor verde.

🔴 **Fora do radar**
- A aeronave é desenhada na cor vermelha.

---

## 🛠️ Tecnologias Utilizadas

- C#
- Windows Forms
- Graphics
- PaintEvent
- Pen
- Coordenadas 2D
- Matemática aplicada à computação gráfica

---

## 📂 Organização do Código

### `DesenhaArco()`

Responsável por desenhar o círculo do radar utilizando cálculos trigonométricos.

### `PintaPonto()`

Responsável por desenhar os pontos utilizados no radar.

### `PintaAeronave()`

Responsável por desenhar os pequenos círculos que representam as aeronaves.

### `Form1_Paint()`

Evento responsável por atualizar e desenhar automaticamente o radar e as aeronaves.

---

## ▶️ Como Executar

1. Clone o repositório:


git clone URL_DO_REPOSITORIO


2. Abra o projeto no Visual Studio.

3. Execute o programa.

4. O radar será desenhado automaticamente na tela.

---

## 📷 Resultado Esperado

O sistema apresenta:

- Um radar circular no centro da tela.
- Aeronaves representadas por pequenos círculos.
- Aeronaves dentro do alcance em verde.
- Aeronaves fora do alcance em vermelho.

---
