// Bridge Pattern main intent is to decouple abstraction from implementation
// Use it when (My opinion)
// 1) You find combinations which leads to expansion in Inheritance (e.g adding 2 classes for only 1 required type) 
// 2) (what step 1 means) If 2 orthogonal dimensions exist (2 independent types exist)
// Implementation
// 1) Separate the 2 independent dimensions into "Abstraction" and "Implementation" components
// 2) Add composition relation in "Abstraction" for "Implementation" 
// In some cases , the "Abstraction" is not just definitions
// Both can have implementation and complete each other

// This e.g is about combination of Keys and Shapes , each Shape have a key with different behavior

using Software.Design.Patterns.Bridge;

// Notice we created combination of objects (classes) without using only inheritance
// If inheritance was used in this e.g a base class with all object combinations inheriting from it
var prismRedKey = new Prism(new RedKey());
prismRedKey.Operation();
var circleBlueKey = new Prism(new BlueKey());
circleBlueKey.Operation();

// Note that this can be used in conjunction with "Adapter" Design pattern (adapter = concrete implementor)
// BUT Adapter Design Pattern is used ONLY for classes that already exists
// unlike Bridge for new designs 