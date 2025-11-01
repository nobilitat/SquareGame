class SquareGameUI {
    constructor() {
        this.apiBaseUrl = 'http://localhost:5000';
        this.boardSize = 5;
        this.playerColor = 'w';
        this.computerColor = 'b';
        this.currentPlayer = 'w';
        this.gameBoard = [];
        this.isGameActive = false;

        this.initialize();
    }

    initialize() {
        this.elements = {
            boardSize: document.getElementById('boardSize'),
            playerColor: document.getElementById('playerColor'),
            startGame: document.getElementById('startGame'),
            newGame: document.getElementById('newGame'),
            gameStatus: document.getElementById('gameStatus'),
            currentPlayer: document.getElementById('currentPlayer'),
            gameBoard: document.getElementById('gameBoard'),
            loadingOverlay: document.getElementById('loadingOverlay'),
            controls: document.querySelector('.controls')
        };

        this.elements.startGame.addEventListener('click', () => this.startGame());
        this.elements.newGame.addEventListener('click', () => this.resetGame());

        this.testApiConnection();
    }

    async testApiConnection() {
        try {
            console.log('Проверяем подключение к:', this.apiBaseUrl);

            const response = await fetch(`${this.apiBaseUrl}/api/game/squares/gameStatus`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    size: 5,
                    data: " ".repeat(25),
                    nextPlayerColor: "w"
                })
            });

            if (response.ok) {
                console.log('✅ Соединение с сервером установлено!');
                this.elements.gameStatus.textContent = '✅ Соединение с сервером установлено. Нажмите "Начать игру"';
                this.elements.gameStatus.style.color = '#27ae60';
            } else {
                throw new Error(`HTTP error: ${response.status}`);
            }
        } catch (error) {
            console.error('❌ Ошибка подключения к Серверу:', error);
            this.elements.gameStatus.textContent = '❌ Сервер недоступен';
            this.elements.gameStatus.style.color = '#e74c3c';

            this.elements.startGame.style.display = 'none';
        }
    }

    showStartGameButton() {
        this.elements.startGame.classList.remove('hidden');
        this.elements.startGame.classList.add('visible');
        this.elements.newGame.classList.remove('visible');
        this.elements.newGame.classList.add('hidden');
    }

    showNewGameButton() {
        this.elements.startGame.classList.remove('visible');
        this.elements.startGame.classList.add('hidden');
        this.elements.newGame.classList.remove('hidden');
        this.elements.newGame.classList.add('visible');
    }

    startGame() {
        this.boardSize = parseInt(this.elements.boardSize.value);
        this.playerColor = this.elements.playerColor.value;
        this.computerColor = this.playerColor === 'w' ? 'b' : 'w';
        this.currentPlayer = 'w';

        this.initializeBoard();
        this.renderBoard();
        this.isGameActive = true;

        this.showNewGameButton();

        this.elements.gameStatus.textContent = 'Игра началась! Ваш ход.';
        this.elements.gameStatus.style.color = '';
        this.updateCurrentPlayer();

        if (this.currentPlayer === this.computerColor) {
            this.makeComputerMove();
        }
    }

    resetGame() {
        this.isGameActive = false;
        this.gameBoard = [];
        this.elements.gameBoard.innerHTML = '';
        this.showStartGameButton();
        this.elements.gameStatus.textContent = '✅ Готов к игре';
        this.elements.currentPlayer.textContent = '-';
        this.enableInterface();
    }

    initializeBoard() {
        this.gameBoard = Array(this.boardSize).fill().map(() =>
            Array(this.boardSize).fill(null)
        );
    }

    renderBoard() {
        const board = this.elements.gameBoard;
        board.innerHTML = '';

        const cellSize = 50;
        board.style.gridTemplateColumns = `repeat(${this.boardSize}, ${cellSize}px)`;
        board.style.gridTemplateRows = `repeat(${this.boardSize}, ${cellSize}px)`;

        for (let y = 0; y < this.boardSize; y++) {
            for (let x = 0; x < this.boardSize; x++) {
                const cell = document.createElement('div');
                cell.className = 'cell';
                cell.dataset.x = x;
                cell.dataset.y = y;
                cell.addEventListener('click', () => this.handleCellClick(x, y));
                board.appendChild(cell);
            }
        }
    }

    async handleCellClick(x, y) {
        if (!this.isGameActive) return;
        if (this.currentPlayer !== this.playerColor) return;
        if (this.gameBoard[y][x] !== null) return;

        await this.makeMove(x, y, this.playerColor);
    }

    async makeMove(x, y, color) {
        this.gameBoard[y][x] = color;
        this.updateCell(x, y, color);

        try {
            const status = await this.getGameStatus();

            if (status.status === 1) {
                this.isGameActive = false;
                this.elements.gameStatus.textContent = `🎉 ${status.color === 'w' ? 'Белые' : 'Чёрные'} победили!`;
                return;
            }

            if (status.status === 2) {
                this.isGameActive = false;
                this.elements.gameStatus.textContent = '🤝 Ничья!';
                return;
            }

            this.currentPlayer = this.currentPlayer === 'w' ? 'b' : 'w';
            this.updateCurrentPlayer();

            if (this.currentPlayer === this.playerColor) {
                this.elements.gameStatus.textContent = 'Ваш ход!';
            } else {
                this.elements.gameStatus.textContent = 'Ход компьютера';
            }

            if (this.isGameActive && this.currentPlayer === this.computerColor) {
                await this.makeComputerMove();
            }
        } catch (error) {
            console.error('Ошибка:', error);
            this.elements.gameStatus.textContent = '❌ Ошибка связи с API';
            this.enableInterface();
        }
    }

    async makeComputerMove() {
        this.showLoading(true);
        this.elements.gameStatus.textContent = '🤖 Компьютер думает...';

        try {
            await new Promise(resolve => setTimeout(resolve, 1000));

            const move = await this.getComputerMove();
            await this.makeMove(move.x, move.y, this.computerColor);
        } catch (error) {
            console.error('Ошибка хода компьютера:', error);
            this.elements.gameStatus.textContent = '❌ Ошибка связи с API';
        } finally {
            this.showLoading(false);
        }
    }

    showLoading(show) {
        if (show) {
            this.disableInterface();
            this.elements.loadingOverlay.style.display = 'flex';
        } else {
            this.enableInterface();
            this.elements.loadingOverlay.style.display = 'none';
        }
    }

    disableInterface() {
        this.elements.gameBoard.classList.add('disabled');
        this.elements.controls.classList.add('disabled');
    }

    enableInterface() {
        this.elements.gameBoard.classList.remove('disabled');
        this.elements.controls.classList.remove('disabled');
    }

    async getComputerMove() {
        const boardData = this.getBoardDataString();

        const response = await fetch(`${this.apiBaseUrl}/api/game/squares/nextMove`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                size: this.boardSize,
                data: boardData,
                nextPlayerColor: this.computerColor
            })
        });

        if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
        return await response.json();
    }

    async getGameStatus() {
        const boardData = this.getBoardDataString();

        const response = await fetch(`${this.apiBaseUrl}/api/game/squares/gameStatus`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                size: this.boardSize,
                data: boardData,
                nextPlayerColor: this.currentPlayer
            })
        });

        if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
        return await response.json();
    }

    getBoardDataString() {
        let result = '';
        for (let y = 0; y < this.boardSize; y++) {
            for (let x = 0; x < this.boardSize; x++) {
                result += this.gameBoard[y][x] || ' ';
            }
        }
        return result;
    }

    updateCell(x, y, color) {
        const cell = document.querySelector(`.cell[data-x="${x}"][data-y="${y}"]`);
        cell.className = `cell ${color === 'w' ? 'white' : 'black'}`;
    }

    updateCurrentPlayer() {
        const playerText = this.currentPlayer === 'w' ? '⚪ Белые' : '⚫ Чёрные';
        this.elements.currentPlayer.textContent = playerText;
    }
}

document.addEventListener('DOMContentLoaded', () => {
    new SquareGameUI();
});