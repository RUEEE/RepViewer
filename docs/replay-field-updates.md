# 录像字段更新

偏移相对于解码后的总体头或 Stage 头。`_` 前缀表示已知隐藏量。`—` 表示此前未定义。TH09 对手字段相对于对手 Stage 头。

|游戏|偏移|原字段名称|修改字段名称（尽量驼峰）|描述|
|---|---|---|---|---|
|TH07|总体 `+0x04`|`Date + _unk_Unknown09`|`Date`|录像日期|
|TH07|总体 `+0x0A`|`Name + _unk_Unknown12 + _unk_Unknown13 + _unk_Unknown13_d1`|`Name`|玩家名缓冲区|
|TH07|总体 `+0x16`|`_unk_Unknown13_d1`|`_ReplayVersion`|存档版本|
|TH07|总体 `+0x1C`|`_unk_Unknown1c`|`_Configuration`|游戏配置|
|TH07|总体 `+0x74`|`_unk_Unknown1c`|`_SlowRate2`|附加处理落率|
|TH07|Stage `+0x18`|`_unk_Unknown18`|`ExtendCount`|蓝点奖残次数|
|TH07|Stage `+0x20`|`_unk_Unknown18_b1`|`Rng`|关卡随机数种子|
|TH07|Stage `+0x26`|`_unk_Unknown26`|`PowerItemCountForScore`|计分用灵力道具计数|
|TH08|总体 `+0x01`|`_unk_Unknown00`|`_MinorVersion`|次版本号|
|TH08|总体 `+0x04`|`Date + _unk_Unknown09`|`Date`|录像日期|
|TH08|总体 `+0x13`|`_unk_Unknown12`|`StagePractice`|关卡练习标记|
|TH08|总体 `+0x16`|`_unk_Unknown16`|`SpellName`|符卡名称|
|TH08|总体 `+0x46`|`_unk_Unknown16`|`_MajorVersion`|主版本号|
|TH08|总体 `+0x4C`|`_unk_Unknown4c`|`_ConfigurationBeforeShotSlow`|配置块前段|
|TH08|总体 `+0x73`|`_unk_Unknown73`|`_ConfigurationAfterShotSlow`|配置块后段|
|TH08|总体 `+0xB4`|—|`ClearState`|通关状态|
|TH08|Stage `+0x0C`|`Time`|`ExtendCount`|蓝点奖励残机累计数|
|TH08|Stage `+0x1A`|`_unk_Unknown1a`|`Rng`|关卡随机数种子|
|TH08|Stage `+0x20`|`_unk_Unknown20`|`PowerItemCountForScore`|计分用灵力道具计数|
|TH09|总体 `+0x1C`|—|`_Configuration`|游戏配置|
|TH09|总体 `+0x124`|—|`GameMode`|游戏模式|
|TH09|总体 `+0x125`|—|`VersusMode`|对战模式|
|TH09|总体 `+0x126`|—|`PlayerHealthP1`|P1 血量设置|
|TH09|总体 `+0x127`|—|`PlayerHealthP2`|P2 血量设置|
|TH09|Stage `+0x04`|`Pair`|`Rng`|P1 随机数种子|
|TH09|Stage `+0x04`|—|`OpponentRng`|对手随机数种子|
|TH09|Stage `+0x0A`|`_unk_Unknown0a`|`CpuLevel`|CPU 等级|
|TH09|Stage `+0x0A`|—|`OpponentCpuLevel`|对手 CPU 等级|
|TH09|Stage `+0x0C`|`_unk_Unknown0c`|`Background`|背景编号|
|TH09|Stage `+0x0C`|—|`OpponentBackground`|对手背景编号|
|TH09|Stage `+0x10`|`_unk_Unknown0c`|`ExtendCount`|奖残次数|
|TH09|Stage `+0x10`|—|`OpponentExtendCount`|对手奖残次数|
|TH10|总体 `+0x14`|`_unk_Unknown14`|`_ConfigVersion`|设置快照版本|
|TH10|总体 `+0x18`|`_unk_Unknown14`|`_ConfigKeys`|按键映射|
|TH10|总体 `+0x2A`|`_unk_Unknown14`|`_ConfigAxisX`|手柄 X 轴阈值|
|TH10|总体 `+0x2C`|`_unk_Unknown14`|`_ConfigAxisY`|手柄 Y 轴阈值|
|TH10|总体 `+0x2E`|`_unk_Unknown14`|`_ConfigColorDepth`|色深选项|
|TH10|总体 `+0x2F`|`_unk_Unknown14`|`_ConfigMusic`|音乐选项|
|TH10|总体 `+0x30`|`_unk_Unknown14`|`_ConfigSoundEffects`|音效选项|
|TH10|总体 `+0x31`|`_unk_Unknown14`|`_ConfigWindowed`|窗口模式选项|
|TH10|总体 `+0x32`|`_unk_Unknown14`|`_ConfigFrameSkip`|跳帧选项|
|TH10|总体 `+0x34`|`_unk_Unknown14`|`_ConfigMusicVolume`|音乐音量|
|TH10|总体 `+0x35`|`_unk_Unknown14`|`_ConfigEffectsVolume`|音效音量|
|TH10|总体 `+0x44`|`_unk_Unknown14`|`_ConfigDisplayFlags`|显示设置位|
|TH10|总体 `+0x60`|`_unk_Unknown60`|`ScoreUnits`|分数个位|
|TH10|Stage `+0x20`|`_unk_Unknown20`|`StageRank`|内部 Rank|
|TH10|Stage `+0x2C`|`_unk_Unknown2c`|`_PlayerHistoryPosition`|33 对有符号 32 位历史坐标|
|TH10|Stage `+0x134`|`_unk_Unknown134`|`_OptionTargets`|子机目标坐标|
|TH10|Stage `+0x154`|`_unk_Unknown134`|`_OptionPositions`|子机当前坐标|
|TH10|Stage `+0x174`|`_unk_Unknown134`|`_OptionOffsets`|子机偏移|
|TH10|Stage `+0x194`|`_unk_Unknown134`|`_OptionFocusedOffsets`|子机低速偏移|
|TH10|Stage `+0x1B4`|`_unk_Unknown134`|`ScoreUnits`|分数个位|
|TH10|Stage `+0x1B8`|`_unk_Unknown134`|`ExtendIndex`|奖残索引|
|TH10|Stage `+0x1BC`|`_unk_Unknown134`|`Focused`|低速状态|
|TH10|Stage `+0x1C0`|`_unk_Unknown134`|`_StageFlags`|关卡标志字|
|TH11|Stage `+0x1C`|`_unk_Unknown1c`|`StageRank`|游戏内部动态 Rank|
|TH11|Stage `+0x20`|`_unk_Unknown1c`|`XPositionRaw`|有符号定点 X 坐标|
|TH11|Stage `+0x24`|`_unk_Unknown1c`|`YPositionRaw`|有符号定点 Y 坐标|
|TH11|Stage `+0x28`|`_unk_Unknown1c`|`Continues`|续关次数|
|TH11|Stage `+0x2C`|`_unk_Unknown1c`|`ExtendCount`|奖残次数|
|TH11|Stage `+0x30`|`_unk_Unknown1c`|`Focused`|低速射击状态|
|TH11|Stage `+0x38`|`_unk_Unknown38`|`_WeaponMode`|魔理沙 B 火力模式 0～4|
|TH11|Stage `+0x3C`|`_unk_Unknown38`|`_SpellTimesRaw`|符卡计时|
|TH12|总体 `+0x0C`|`Timestamp + _unk_Unknown10`|`Timestamp`|64 位时间戳|
|TH12|总体 `+0x6C`|`_unk_Unknown6c`|`Continues`|续关次数|
|TH12|Stage `+0x2C`|`_unk_Unknown2c`|`StageRank`|游戏内部动态 Rank|
|TH12|Stage `+0x30`|`_unk_Unknown2c`|`XPositionRaw`|有符号定点 X 坐标|
|TH12|Stage `+0x34`|`_unk_Unknown2c`|`YPositionRaw`|有符号定点 Y 坐标|
|TH12|Stage `+0x4C`|`_unk_Unknown48`|`_SpellTimesRaw`|符卡计时数组|
|TH13|总体 `+0x00`|`Name`|`Name`|玩家名|
|TH13|总体 `+0x0A`|`Name`|`ReplayModeFlags`|回放模式位|
|TH13|总体 `+0x70`|`_unk_Unknown6c`|`SelectedSpellId`|选中符卡 ID|
|TH13|Stage `+0x14`|`_unk_Unknown14`|`Character`|角色编号|
|TH13|Stage `+0x20`|`_unk_Unknown20`|`Difficulty`|难度|
|TH13|Stage `+0x24`|`_unk_Unknown20`|`Continues`|续关次数|
|TH13|Stage `+0x30`|`_unk_Unknown30`|`SelectedSpellId`|选中符卡 ID|
|TH13|Stage `+0x3C`|`_unk_Unknown3c`|`PivBase`|基础点值|
|TH13|Stage `+0x40`|`_unk_Unknown3c`|`PivMax`|点值上限|
|TH13|Stage `+0x48`|`_unk_Unknown48`|`PowerMax`|灵力上限|
|TH13|Stage `+0x4C`|`_unk_Unknown48`|`PowerStep`|灵力步长|
|TH13|Stage `+0x6C`|`_unk_Unknown68`|`Focused`|低速射击状态|
|TH13|Stage `+0x70`|`_SpellTimesRaw + _unk_Unknownc0`|`_SpellTimesRaw`|含原本未知的第 21 项|
|TH14|总体 `+0x00`|`Name`|`Name`|玩家名|
|TH14|总体 `+0x0A`|`Name`|`ReplayModeFlags`|录像模式标志|
|TH14|总体 `+0x90`|`_unk_Unknown8c`|`SpellPracticeId`|符卡练习 ID|
|TH14|Stage `+0x14`|`_unk_Unknown14`|`Character`|角色编号|
|TH14|Stage `+0x18`|`_unk_Unknown14`|`ShotType`|机体类型|
|TH14|Stage `+0x20`|`_unk_Unknown20`|`Difficulty`|难度|
|TH14|Stage `+0x24`|`_unk_Unknown20`|`Continues`|续关次数|
|TH14|Stage `+0x28`|`_unk_Unknown20`|`StageRank`|游戏内部动态 Rank|
|TH14|Stage `+0x30`|`_unk_Unknown30`|`SpellPracticeId`|符卡练习 ID|
|TH14|Stage `+0x34`|`_unk_Unknown30`|`PointItems`|已拾取蓝点数|
|TH14|Stage `+0x3C`|`_unk_Unknown3c`|`PivMin`|点值下限|
|TH14|Stage `+0x40`|`_unk_Unknown3c`|`PivMax`|点值上限|
|TH14|Stage `+0x48`|`_unk_Unknown48`|`PowerMax`|灵力上限|
|TH14|Stage `+0x4C`|`_unk_Unknown48`|`PowerStep`|灵力步长|
|TH14|Stage `+0x84`|`PocCount`|`Focused`|原版 IDA 确认的低速射击状态|
|TH14|Stage `+0xD8`|`_unk_Unknownd8`|`_StageFlags`|关卡状态标志|
|TH15|总体 `+0x0C`|`Timestamp + _unk_Unknown10`|`Timestamp`|64 位 Unix 时间戳|
|TH15|总体 `+0x9C`|`_unk_Unknown9c`|`Continues`|续关次数|
|TH15|总体 `+0xA0`|`_unk_Unknown9c`|`SpellPracticeId`|符卡练习 ID|
|TH15|Stage `+0x0C`|`_unk_Unknown0c`|`XPositionRaw`|有符号定点 X 坐标|
|TH15|Stage `+0x10`|`_unk_Unknown0c`|`YPositionRaw`|有符号定点 Y 坐标|
|TH15|Stage `+0x14`|`_unk_Unknown0c`|`CurrentStage`|当前关编号|
|TH15|Stage `+0x18`|`_unk_Unknown0c`|`StartingStage`|起始关编号|
|TH15|Stage `+0x1C`|`_unk_Unknown0c`|`Chapter`|章节|
|TH15|Stage `+0x20`|`_unk_Unknown0c`|`StageFrame`|关卡帧号|
|TH15|Stage `+0x24`|`_unk_Unknown0c`|`RunClock`|本局累计计时|
|TH15|Stage `+0x28`|`_unk_Unknown0c`|`Character`|角色编号|
|TH15|Stage `+0x2C`|`_unk_Unknown0c`|`ShotType`|机体类型|
|TH15|Stage `+0x34`|`Rank`|`Difficulty`|难度|
|TH15|Stage `+0x3C`|`_unk_Unknown3c`|`StageRank`|游戏内部动态 Rank|
|TH15|Stage `+0x70`|`_unk_Unknown70`|`CheckpointPower`|检查点灵力|
|TH15|Stage `+0x88`|`_unk_Unknown88`|`ChapterValue`|章节点值|
|TH15|Stage `+0x90`|`_unk_Unknown88`|`ChapterCount`|章节计数|
|TH15|Stage `+0x94`|`_unk_Unknown88`|`_CollectionTimer`|收点计时器|
|TH15|Stage `+0x98`|`_unk_Unknown88`|`_CollectionPosition`|收点位置|
|TH15|Stage `+0xA4`|`_unk_Unknown88`|`AlternatingPieces`|交替碎片状态|
|TH15|Stage `+0xA8`|`_unk_Unknown88`|`ChapterEnemyTotal`|章节敌人总数|
|TH15|Stage `+0xAC`|`_unk_Unknown88`|`ChapterEnemiesDefeated`|章节敌人击破数|
|TH15|Stage `+0xB0`|`_unk_Unknown88`|`_MusicName`|BGM 名称|
|TH15|Stage `+0x1B8`|`_unk_Unknown88`|`_StageDeaths`|各关 Miss 计数|
|TH15|Stage `+0x1DC`|`_unk_Unknown88`|`ChapterDeaths`|章节 Miss 数|
|TH15|Stage `+0x1E0`|`_unk_Unknown88`|`Focused`|低速射击状态|
|TH15|Stage `+0x1E4`|`_unk_Unknown88`|`_SpellTimesRaw`|符卡计时|
|TH15|Stage `+0x234`|`_unk_Unknown88`|`NewRun`|新局标记|
|TH17|总体 `+0x10`|`Timestamp + _unk_Unknown14`|`Timestamp`|64 位 Unix 时间戳|
|TH17|总体 `+0x98`|`_unk_Unknown98`|`Continues`|续关次数|
|TH17|总体 `+0x9C`|`_unk_Unknown98`|`SpellPracticeId`|符卡练习 ID|
|TH17|Stage `+0x0C`|`_unk_Unknown0c`|`XPositionRaw`|有符号定点 X 坐标|
|TH17|Stage `+0x10`|`_unk_Unknown0c`|`YPositionRaw`|有符号定点 Y 坐标|
|TH17|Stage `+0x14`|`_unk_Unknown0c`|`CurrentStage`|当前关编号|
|TH17|Stage `+0x18`|`_unk_Unknown0c`|`StartingStage`|起始关编号|
|TH17|Stage `+0x1C`|`_unk_Unknown0c`|`Chapter`|章节|
|TH17|Stage `+0x2C`|`_unk_Unknown0c`|`Character`|角色编号|
|TH17|Stage `+0x30`|`_unk_Unknown0c`|`AnimalType`|动物灵类型|
|TH17|Stage `+0x38`|`_unk_Unknown38`|`Difficulty`|难度|
|TH17|Stage `+0x3C`|`_unk_Unknown38`|`Continues`|续关次数|
|TH17|Stage `+0x40`|`_unk_Unknown38`|`StageRank`|游戏内部动态 Rank|
|TH17|Stage `+0x48`|`_unk_Unknown48`|`ChapterGraze`|章节擦弹数|
|TH17|Stage `+0x4C`|`_unk_Unknown48`|`SpellPracticeId`|符卡练习 ID|
|TH17|Stage `+0x60`|`_unk_Unknown60`|`PivBase`|基础点值|
|TH17|Stage `+0x64`|`_unk_Unknown60`|`PivMax`|点值上限|
|TH17|Stage `+0x6C`|`_unk_Unknown6c`|`PowerMax`|灵力上限|
|TH17|Stage `+0x70`|`_unk_Unknown6c`|`PowerStep`|灵力步长|
|TH17|Stage `+0x80`|`_unk_Unknown80`|`LifePieceTier`|残机碎片门槛档位|
|TH17|Stage `+0x8C`|`_unk_Unknown8c`|`InitialBombs`|初始 Bomb 数|
|TH17|Stage `+0x90`|`_unk_Unknown8c`|`ChapterEnemyTotal`|章节敌人总数|
|TH17|Stage `+0x94`|`_unk_Unknown8c`|`ChapterEnemiesDefeated`|章节敌人击破数|
|TH17|Stage `+0x98`|`_unk_Unknown8c`|`SpiritCount`|持有动物灵数|
|TH17|Stage `+0xB0`|`_unk_UnknownB0`|`SpiritReserveCount`|备用动物灵数|
|TH17|Stage `+0xB4`|`_unk_UnknownB0`|`_SpiritReserve`|备用动物灵|
|TH17|Stage `+0xC8`|`_unk_UnknownB0`|`_RoarRewardAge`|奖励计时器|
|TH17|Stage `+0xDC`|`_unk_UnknownB0 + InitialRoarTime + _unk_UnknownE4`|`_RoarCountdown`|暴走倒计时器|
|TH17|Stage `+0xF4`|`_unk_UnknownE4`|`RoarType`|暴走类型|
|TH17|Stage `+0xF8`|`_unk_UnknownE4`|`RoarExtension`|暴走延长量|
|TH17|Stage `+0xFC`|`_unk_UnknownE4`|`_RoarFlags`|Roar Flags|
|TH17|Stage `+0x100`|`_unk_UnknownE4`|`Focused`|低速射击状态|
|TH17|Stage `+0x104`|`_unk_UnknownE4`|`_SpellTimesRaw`|符卡计时|
|TH20|总体 `+0x18`|`TotalScore + _unk_Unknown1c`|`TotalScore`|完整 64 位分数|
|TH20|Stage `+0x04`|`_unk_Unknown04`|`Rng`|32 位随机数种子|
|TH20|Stage `+0x70`|`Score + _unk_Unknown74`|`Score`|完整 64 位分数|
|TH20|Stage `+0xB0`|`_unk_UnknownA4`|`BasePointValue`|蓝点基础点值|
|TH20|Stage `+0x258`|`_unk_Unknown158`|`Continues`|续关次数|
|TH20|Stage `+0x298`|`_unk_Unknown158`|`_StageFlags`|关卡状态标志|

TH20 Stage `+0xB4` 保留 `Piv` 及现有展示换算。该累计量与 `+0xB0` 的基础点值都参与蓝点计分。TH10 配置中用途待确认的选项、模式字节和保留字节继续标为未知。TH17 的新增字段按已核对的正式版布局接入。

后续调整：TH07/08/09/10 的配置统一为 `Configuration` 详情行。TH08（总体 `+0x4C`）及 TH10（总体 `+0x14`）按子字段展示，TH07/09 保留为原始块。TH10 的历史坐标及四组子机坐标使用有符号 32 位定点 X/Y 数组，单位为 1/100 像素。TH14 的 `+0x64` 改为 `PocComboTotal`，`+0x6C/+0x70` 分别为有符号的 `PocComboCount/PocComboTimer`，`+0x74/+0x78/+0x7C` 为三项浮点坐标；`+0x68` 保持未知。

### TH16 新逆向字段

对照 eagler-touhou `be694c456` 的 `ports/th16/web/cpp/game/ReplayGlobals.cpp`、`ReplayRecording.cpp` 和 `TitleScene.cpp`。全局快照的相对偏移需加 `0x14`，才是 Stage 头内偏移。

| 位置 | 更新 |
|---|---|
| 总体 `+0x0A/+0x88/+0x94/+0x98` | 录像模式标志、机体索引附加量、续关次数及符卡练习 ID |
| Stage `+0x0C–0x33` | 定点坐标、关卡、符卡、帧计数、机体和子季节 |
| Stage `+0x38/+0x40/+0x48/+0x4C` | 补正难度与动态 Rank 的区分，新增累计擦弹与回放选择状态 |
| Stage `+0x54/+0x58` | `+0x54` 恢复为未知，`PointItems` 改读 `+0x58` |
| Stage `+0x60/+0x64/+0x6C/+0x70/+0x80` | 初始点值、点值上限、灵力上限、灵力步长、奖残索引 |
| Stage `+0x94–0xB3`、`+0xBC–0xDB` | 子季节槽步长与阈值，分别为有符号 `int[8]`，双击 `...` 查看 |
| Stage `+0xE4`、`+0xEC–0x108`（字段起始偏移） | 自动回收状态及坐标、炸弹碎片道具计数与击破奖励状态 |
| Stage `+0x23C–0x293` | 低速状态、已有的 20 个符卡计时槽、关卡标志（bit 0 为新局） |

其余未确认的槽位（包括 `+0x10C–0x23B`）继续保留原始字节；TH18 不变。
