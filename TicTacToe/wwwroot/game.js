// Элементы интерфейса
const titleScreen = document.getElementById('titleScreen');
const gameScreen = document.getElementById('gameScreen');
const startGameBtn = document.getElementById('startGame');
const backToMenuBtn = document.getElementById('backToMenu');
const boardElement = document.getElementById('board');
const gameStatusElement = document.getElementById('gameStatus');
// 0-2 - сложность, 3 - два игрока
let gameDifficulty = document.querySelector('input[name="gameMode"]:checked').value;
// 0 - X, 1 - O
let playerSide = document.querySelector('input[name="playerRole"]:checked').value;
let isGameOver = false;
let gameId = null;
let isMakingMove = false;
const computerDelay = 400;



// Инициализация игры
async function initGame() {
    gameDifficulty = document.querySelector('input[name="gameMode"]:checked').value;
    playerSide = document.querySelector('input[name="playerRole"]:checked').value;
    isGameOver = false;

    try {
        playerSide = gameDifficulty == 3 ? 0 : playerSide;

        const response = await fetch('/game', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                id: gameId,
                gameDifficulty: parseInt(gameDifficulty),
                playerSide: parseInt(playerSide)
            })
        });

        if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);

        const gameSession = await response.json();
        gameId = gameSession.id;

        // Переход на игровой экран
        window.history.pushState({}, '', `/game/${gameId}`);
        titleScreen.classList.remove('active');
        gameScreen.classList.add('active');

        
        renderBoard(gameSession.gameField.field);
        updateGameMessage(`Ход: ${gameSession.playerSide == 0 ? 'X' : 'O'}`);

    } catch (error) {
        console.error('Failed to start session:', error);
    }
}


// Обработка хода
async function handleCellClick(e) {
    if (!gameId || isMakingMove) return;

    if (isGameOver) {
        resetGame();
        return;
    }

    const x = parseInt(e.target.dataset.x);
    const y = parseInt(e.target.dataset.y);

    try {
        isMakingMove = true;
        // Получаем текущее состояние всех ячеек
        const currentField = [];
        const cells = document.querySelectorAll('.cell');

        if (cells[y * 3 + x].textContent != '') {
            isMakingMove = false;
            return;
        }

        for (let i = 0; i < 3; i++) {
            currentField[i] = [];
            for (let j = 0; j < 3; j++) {
                const cellIndex = i * 3 + j;
                const cellValue = cells[cellIndex].textContent;
                currentField[i][j] = cellValue === 'X' ? 1 : cellValue === 'O' ? 2 : 0;
            }
        }

        // Обновляем поле с новым ходом
        currentField[y][x] = playerSide == 0 ? 1 : 2;
        renderBoard(currentField);

        const response = await fetch(`/game/${gameId}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                id: gameId,
                gameField: { field: currentField },
                playerSide: parseInt(playerSide),
                gameDifficulty: parseInt(gameDifficulty)
            })
        });

        if (!response.ok) throw new Error('Move failed');

        const gameSession = await response.json();

        if (gameDifficulty != 3 && gameSession.gameState == 0) {
            updateGameMessage(`Ход: ${playerSide == 0 ? 'O' : 'X'}`);
            await new Promise(resolve => setTimeout(resolve, computerDelay)); // Задержка 
        } else if (gameDifficulty == 3) {
            playerSide = gameSession.playerSide;
        }

        renderBoard(gameSession.gameField.field);

        if (gameSession.gameState != 0) {
            isGameOver = true;
            var message = getGameResultMessage(gameSession.gameState);
            updateGameMessage(message);

            // Подсвечиваем выигрышные клетки
            if (gameSession.winningCells) {
                highlightWinningCells(gameSession.winningCells);
            }
        } else {
            updateGameMessage(`Ход: ${playerSide == 0 ? 'X' : 'O'}`);
        }
        isMakingMove = false;
    } catch (error) {
        console.log('Failed while making move: ' + error);
    }
}


function resetGame() {
    // Сбрасываем состояние игры
    isGameOver = false;

    // Убираем подсветку
    document.querySelectorAll('.cell').forEach(cell => {
        cell.classList.remove('winning-cell');
    });

    // Инициализируем новую игру
    initGame();
}


function highlightWinningCells(cells) {
    // Сбрасываем предыдущее выделение
    document.querySelectorAll('.cell').forEach(cell => {
        cell.classList.remove('winning-cell');
    });

    // Добавляем класс к выигрышным клеткам
    cells.forEach(({ x, y }) => {
        const cell = document.querySelector(`.cell[data-x="${y}"][data-y="${x}"]`);
        if (cell) cell.classList.add('winning-cell');
    });
}


// Сообщение о результате
function getGameResultMessage(state) {
    switch (state) {
        case 2: return 'Победа X!';
        case 3: return 'Победа O!';
        default: return 'Ничья!';
    }
}


// Возврат в меню
async function backToMenu() {
    if (gameId) {
        deleteSession(gameId);
    }
    gameId = null;

    // Переключаем экраны
    window.history.pushState({}, '', '/game');
    gameScreen.classList.remove('active');
    titleScreen.classList.add('active');
}


// Обновление сообщения игры
function updateGameMessage(message) {
    gameStatusElement.textContent = message;
}


// Отрисовка игрового поля
function renderBoard(field) {
    boardElement.innerHTML = '';
    try {
        for (let y = 0; y < 3; y++) {
            for (let x = 0; x < 3; x++) {
                const cell = document.createElement('div');
                cell.className = 'cell';
                cell.dataset.x = x;
                cell.dataset.y = y;

                if (field[y][x] === 1) {
                    cell.textContent = 'X';
                } else if (field[y][x] === 2) {
                    cell.textContent = 'O';
                }
                //else {
                cell.addEventListener('click', handleCellClick);
                //}

                boardElement.appendChild(cell);
            }
        }
    } catch (error) {
        console.error('Cant print field:', error);
    }
}


async function deleteSession(id) {
    try {
        // Сохраняем ID перед очисткой
        const gameIdToDelete = id;

        // Отправляем запрос на удаление
        const response = await fetch(`/game/${gameIdToDelete}`, {
            method: 'DELETE',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`Failed to delete session: ${response.status}`);
        }
    } catch (error) {
        console.error('Failed to delete session: ' + error.message);
    }
}


// Улучшенный выбор карточки режима
document.querySelectorAll('.option-card').forEach(card => {
    card.addEventListener('click', function () {
        // Удаляем выделение у всех карточек
        document.querySelectorAll('.option-card').forEach(c => {
            c.classList.remove('selected');
            c.style.transform = 'scale(1)';
        });

        // Добавляем выделение текущей с анимацией
        this.classList.add('selected');
        this.style.transform = 'scale(0.98)';
        setTimeout(() => {
            this.style.transform = 'scale(1)';
        }, 150);

        // Активируем radio-инпут
        this.querySelector('input').checked = true;
    });
});


// Обработчики событий
startGameBtn.addEventListener('click', initGame);
backToMenuBtn.addEventListener('click', backToMenu);

// Выбрать средний уровень по умолчанию
document.getElementById('optionMedium').classList.add('selected');



// Скрытие выбора кем играть, если выбран режим 2 игрока
const playerSelectionDiv = document.querySelector('.player-selection');
const gameModeRadios = document.querySelectorAll('input[name="gameMode"]');

gameModeRadios.forEach(radio => {
    radio.addEventListener('click', function () {
        if (this.value === '3') {
            playerSelectionDiv.style.maxHeight = '0';
            playerSelectionDiv.style.opacity = '0';
            setTimeout(() => {
                playerSelectionDiv.style.display = 'none';
            }, 300);
        } else {
            playerSelectionDiv.style.display = 'block';
            setTimeout(() => {
                playerSelectionDiv.style.maxHeight = '100px';
                playerSelectionDiv.style.opacity = '1';
            }, 10);
        }
    });
});


document.addEventListener('DOMContentLoaded', function () {
    // Проверяем изначально выбранный режим
    const selectedMode = document.querySelector('input[name="gameMode"]:checked').value;
    if (selectedMode === '3') {
        playerSelectionDiv.style.display = 'none';
    }
});


// Удаление сессии, если было закрыто окно
window.addEventListener('beforeunload', async (e) => {
    if (gameId) {
        deleteSession(gameId);
    }
});