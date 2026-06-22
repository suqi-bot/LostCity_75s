# 测试脚本使用说明

## 方式1：QuickTest（最简单，推荐新手）

1. 在Unity中创建空场景
2. 创建空物体，挂载 `QuickTest.cs`
3. 运行场景
4. 按键盘 1-5 测试不同功能：
   - **1**: 测试角色系统
   - **2**: 测试背包系统
   - **3**: 测试生存系统
   - **4**: 测试时间压力
   - **5**: 测试完整游戏流程（模拟5天）

## 方式2：GameSetup（带UI界面）

1. 创建空场景
2. 创建Canvas，添加以下UI元素：
   - TextMeshPro文本：DayText、AliveText、InventoryText、StatusText
   - 按钮：NewGameBtn、AllocateBtn、ExploreBtn、NextDayBtn
3. 创建空物体，挂载 `GameSetup.cs`
4. 在Inspector中绑定UI引用
5. 运行场景

## 方式3：AutoSetup（自动创建UI）

1. 创建空场景
2. 创建空物体，挂载 `AutoSetup.cs`
3. 在Inspector中点击"创建测试场景"按钮
4. 手动绑定GameSetup的UI引用
5. 运行场景

## 控制台输出说明

所有测试结果会输出到Unity Console窗口：
- `[GameTest]`: 游戏逻辑日志
- `[Debug]`: 系统状态日志

## 测试数据

默认初始物资：
- 罐头 x3
- 水 x3  
- 医疗包 x1

角色初始属性：
- 饥饿: 100
- 口渴: 100
- 健康: 100
- 理智: 100
- 辐射: 0

每日消耗：
- 饥饿: -15/天
- 口渴: -20/天
- 理智: -3/天

## 注意事项

- 确保所有Manager脚本已正确挂载
- 如果报错"NullReference"，检查是否所有系统都已初始化
- 使用 `QuickTest.cs` 最简单，无需任何UI配置