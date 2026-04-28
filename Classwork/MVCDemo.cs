/*
mvc stands for model view control it is design pattern used to develop scalable web application 
it sperate application into three different responsibility 
model,view,controller

what is model: it is data layer 
it present application data and business logic e.g.(database interaction ,data vailadation and business rules 


view is ui layer 
it is responsible for UI (what user see in browser)


constroller is brain of MVC it connect model and view it handle user request and application view 
it use 
    recieve request ,call function , save data to view 
*/


public class customer
{
    public string name {get,set};
    public string roll {get,set};
    public string marks {get,set};
}