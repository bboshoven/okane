using AutoMapper;
using MoneyBackend.Models.Transactions;
using MoneyBackend.Services.Models.Transactions;

namespace MoneyBackend.Profiles
{
    public class TransactionProfile : Profile
    {
        public TransactionProfile()
        {
            CreateMap<TransactionOverviewModel, TransactionOverviewViewModel>();
            CreateMap<AddTransactionInputModel, AddTransactionModel>();
            CreateMap<UpdateTransactionInputModel, UpdateTransactionModel>();
            CreateMap<TransactionModel, TransactionViewModel>();
        }
    }
}
