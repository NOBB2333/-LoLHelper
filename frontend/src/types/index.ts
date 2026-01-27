// 类型定义

export interface RankInfo {
    tier: string
    division: string
    lp: number
}

export interface RankData {
    solo: RankInfo
    flex: RankInfo
}

export interface GameInfo {
    gameId: number
    championId: number
    championName?: string
    win: boolean
    kills: number
    deaths: number
    assists: number
    queueId: number
    gameMode?: string
    gameType?: string  // 排位赛、匹配、大乱斗等
    gameTime?: string  // 游戏时间，如 "2小时前"
    gameDuration?: number
    remake: boolean
}

export interface SummonerInfo {
    puuid: string
    summonerId: number
    name: string
    tagLine: string
    level: number
    iconId: number
    championId: number
    teamId: number
    rankInfo: RankData
    kda: [number, number, number]
    recentGames: GameInfo[]
    winRate: number
    premadeGroup?: number // 开黑组标识，相同数字表示一起开黑
}

export interface GameSessionInfo {
    gamePhase: string
    allySummoners: SummonerInfo[]
    enemySummoners: SummonerInfo[]
}

// Mock Data
export function createMockData(): GameSessionInfo {
    const mockNames = ['Hide on bush', 'Faker', 'ShowMaker', 'Chovy', 'Zeus',
        'Canyon', 'Keria', 'Gumayusi', 'Deft', 'BeryL']
    const tiers = ['Challenger', 'Grandmaster', 'Master', 'Diamond', 'Emerald']

    // 定义开黑组（模拟）
    // 蓝队: 0,1,2 是一组开黑，3,4 是另一组
    // 红队: 5,6 是一组开黑，7 单排，8,9 是一组
    const premadeGroups: Record<number, number> = {
        0: 1, 1: 1, 2: 1,  // 蓝队第一组
        3: 2, 4: 2,         // 蓝队第二组
        5: 3, 6: 3,         // 红队第一组
        // 7 is solo
        8: 4, 9: 4          // 红队第二组
    }

    const createMockSummoner = (i: number): SummonerInfo => {
        const games: GameInfo[] = []
        // 生成20场战绩
        const gameTypes = ['单双排位', '灵活排位', '匹配模式', '大乱斗', '云顶之弈']
        const timeUnits = ['分钟前', '小时前', '天前']

        for (let j = 0; j < 20; j++) {
            const typeIdx = Math.floor(Math.random() * gameTypes.length)
            const timeValue = j < 5 ? Math.floor(Math.random() * 60) + 1 :
                j < 10 ? Math.floor(Math.random() * 24) + 1 :
                    Math.floor(Math.random() * 7) + 1
            const timeUnit = j < 5 ? timeUnits[0] : j < 10 ? timeUnits[1] : timeUnits[2]

            games.push({
                gameId: Math.floor(Math.random() * 900000) + 100000,
                championId: Math.floor(Math.random() * 200) + 1,
                win: Math.random() > 0.5,
                kills: Math.floor(Math.random() * 20),
                deaths: Math.floor(Math.random() * 12),
                assists: Math.floor(Math.random() * 25),
                queueId: [420, 440, 430, 450, 1100][typeIdx] ?? 420,
                gameType: gameTypes[typeIdx],
                gameTime: `${timeValue}${timeUnit}`,
                remake: Math.random() < 0.05 // 5% 概率重开
            })
        }

        const kills = games.reduce((sum, g) => sum + g.kills, 0)
        const deaths = games.reduce((sum, g) => sum + g.deaths, 0)
        const assists = games.reduce((sum, g) => sum + g.assists, 0)
        const wins = games.filter(g => g.win && !g.remake).length

        // 段位逻辑
        const tier = tiers[Math.floor(Math.random() * tiers.length)] ?? 'Diamond'
        // 大师以上没有级位 (Division)
        const hasDivision = !['Master', 'Grandmaster', 'Challenger'].includes(tier)
        const division = hasDivision ? `${Math.floor(Math.random() * 4) + 1}` : ''

        return {
            puuid: `puuid-${i}`,
            summonerId: 10000 + i,
            name: mockNames[i] ?? `Player${i}`,
            tagLine: `KR${Math.floor(Math.random() * 9) + 1}`,
            level: Math.floor(Math.random() * 900) + 100,
            iconId: Math.floor(Math.random() * 50) + 1,
            championId: Math.floor(Math.random() * 200) + 1,
            teamId: i < 5 ? 100 : 200,
            rankInfo: {
                solo: {
                    tier: tier,
                    division: division,
                    lp: Math.floor(Math.random() * 1000)
                },
                flex: {
                    tier: tier,
                    division: division,
                    lp: Math.floor(Math.random() * 1000)
                }
            },
            kda: [kills, deaths, assists],
            recentGames: games,
            winRate: (wins / games.filter(g => !g.remake).length) * 100,
            premadeGroup: premadeGroups[i] // 开黑组标识
        }
    }

    return {
        gamePhase: 'InProgress',
        allySummoners: [0, 1, 2, 3, 4].map(createMockSummoner),
        enemySummoners: [5, 6, 7, 8, 9].map(createMockSummoner)
    }
}
