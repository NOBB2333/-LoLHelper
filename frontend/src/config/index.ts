// 应用配置
export const config = {
    // 应用信息
    app: {
        title: 'LoL Helper',
        subtitle: '游戏对局信息助手',
    },

    // 轮询配置
    polling: {
        interval: 3000, // 轮询间隔 (ms)
    },

    // 资源 URL
    assets: {
        profileIconBase: 'https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/v1/profile-icons',
        championIconBase: 'https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/v1/champion-icons',
    },

    // 段位颜色
    rankColors: {
        'Challenger': '#f4c874',
        'Grandmaster': '#cd4545',
        'Master': '#9d48e0',
        'Diamond': '#576bce',
        'Emerald': '#0a9c68',
        'Platinum': '#4e9996',
        'Gold': '#cd8837',
        'Silver': '#80989d',
        'Iron': '#5a5959',
        'Unranked': '#666',
    } as Record<string, string>,

    // 段位名称汉化
    tierTranslations: {
        'Challenger': '王者',
        'Grandmaster': '宗师',
        'Master': '大师',
        'Diamond': '钻石',
        'Emerald': '翡翠',
        'Platinum': '铂金',
        'Gold': '黄金',
        'Silver': '白银',
        'Bronze': '青铜',
        'Iron': '黑铁',
        'Unranked': '未定',
        'NA': '未定'
    } as Record<string, string>,

    // 开黑组颜色（不同组用不同颜色边框标识）
    premadeColors: [
        '#22c55e', // 绿色 - 组1
        '#f59e0b', // 橙色 - 组2
        '#8b5cf6', // 紫色 - 组3
        '#06b6d4', // 青色 - 组4
        '#ec4899', // 粉色 - 组5
        '#84cc16', // 黄绿 - 组6
    ] as string[],
}
