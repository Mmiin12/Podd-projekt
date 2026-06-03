create database podd;
use podd;

create table rssflow (
	id int auto_increment primary key,
    name varchar(99),
    url varchar(99)
);

create table category (
	id int auto_increment primary key,
    name varchar(99)
);

create table rssCategorying (
	rssflowId int,
    categoryId int,
    primary key(rssflowId, categoryId),
    foreign key(rssflowId) references rssflow(id),
    foreign key(categoryId) references category(id)
);